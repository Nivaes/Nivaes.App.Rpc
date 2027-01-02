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
            Action<IServiceProvider, RpcClientOptionsBuilder> configureAction,
            Action<IServiceProvider, TContext> optionsAction)
            where TContext : LiteDBContext
        {
            ArgumentNullException.ThrowIfNull(configureAction);
            ArgumentNullException.ThrowIfNull(optionsAction);

            RpcHostExtension.AddRpcClient(builder, configureAction);

            builder.Services.AddSingleton<RpcSyncCacheLiteDatabase<TContext>>(sp =>
            {
                var options = sp.GetRequiredService<RpcClientOptions>();
                return new RpcSyncCacheLiteDatabase<TContext>(options.FilePathDbCache!);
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
