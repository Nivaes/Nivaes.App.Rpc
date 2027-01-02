using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.LiteDB;

namespace Nivaes.App.Rpc.Client.Hosting
{
    public static class RpcLiteDBHostExtension
    {
        internal static IServiceProvider? ServiceProvider;

        public static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            Action<RpcClientOptionsBuilder> configure,
            Action<IServiceProvider, TContext> optionsAction)
            where TContext : LiteDBContext
        {
            ArgumentNullException.ThrowIfNull(configure);

            var optionsBuilder = new RpcClientOptionsBuilder();
            configure(optionsBuilder);
            return AddRpcClient<TContext>(builder, optionsBuilder.Build(), optionsAction);
        }

        public static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            RpcClientOptions options,
            Action<IServiceProvider, TContext> optionsAction)
            where TContext : LiteDBContext
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(optionsAction);
            options.Validate();

            return AddRpcClientCore<TContext>(builder, options.Url, options.IdRepository, options.IdTenant,
                options.IdClient, optionsAction);
        }

        private static IHostApplicationBuilder AddRpcClientCore<TContext>(this IHostApplicationBuilder builder,
            Uri url,
            uint idRepository,
            uint idTenant,
            uint idClient,
            Action<IServiceProvider, TContext> optionsAction)
            where TContext : LiteDBContext
        {
            RpcHostExtension.AddRpcClient(builder, new RpcClientOptions
            {
                Url = url,
                IdRepository = idRepository,
                IdTenant = idTenant,
                IdClient = idClient
            });

            builder.Services.AddSingleton<RpcSyncCacheLiteDatabase<TContext>>(sp =>
            {
                var contextType = typeof(TContext);
                return new RpcSyncCacheLiteDatabase<TContext>($"syncache-{contextType.Name}.db");
            });
            builder.Services.AddSingleton<LiteDBSyncDataInterceptor<TContext>>();

            builder.Services.AddSingleton<TContext>(sp =>
            {
                var context = ActivatorUtilities.CreateInstance<TContext>(sp);
                context.RecordChanged += sp.GetRequiredService<LiteDBSyncDataInterceptor<TContext>>().OnRecordChanged;
                optionsAction(sp, context);
                return context;
            });

            builder.Services.AddHostedService<Nivaes.App.Rpc.Client.LiteDB.RpcSyncDataWorker<TContext>>();

            return builder;
        }
    }
}
