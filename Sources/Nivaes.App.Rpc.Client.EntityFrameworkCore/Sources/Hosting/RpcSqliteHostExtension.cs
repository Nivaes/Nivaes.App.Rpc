using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.Client.EntityFrameworkCore;

namespace Nivaes.App.Rpc.Client.Hosting
{
    public static class RpcSqliteHostExtension
    {
        internal static IServiceProvider? ServiceProvider;

        public static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            Action<RpcClientOptionsBuilder> configure,
            Action<IServiceProvider, DbContextOptionsBuilder> optionsAction)
            where TContext : DbContext
        {
            ArgumentNullException.ThrowIfNull(configure);

            var optionsBuilder = new RpcClientOptionsBuilder();
            configure(optionsBuilder);
            return AddRpcClient<TContext>(builder, optionsBuilder.Build(), optionsAction);
        }

        public static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            RpcClientOptions options,
            Action<IServiceProvider, DbContextOptionsBuilder> optionsAction)
            where TContext : DbContext
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(optionsAction);
            options.Validate();

            var filePathDbCache = string.IsNullOrWhiteSpace(options.FilePathDbCache)
                ? $"syncache-{typeof(TContext).Name}.db"
                : options.FilePathDbCache;

            return AddRpcClientCore<TContext>(builder, options.Url, options.IdRepository, options.IdTenant,
                options.IdClient, filePathDbCache, optionsAction);
        }

        private static IHostApplicationBuilder AddRpcClientCore<TContext>(this IHostApplicationBuilder builder,
            Uri url,
            uint idRepository,
            uint idTenant,
            uint idClient,
            string filePathDbCache,
            Action<IServiceProvider, DbContextOptionsBuilder> optionsAction)
            where TContext : DbContext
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
                //var contextType = typeof(TContext);
                ////var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                //var filePath = Path.Combine(pathCache, $"syncache-{contextType.Name}.db");
                //var filePath = $"syncache-{contextType.Name}.db";

                return new RpcSyncCacheLiteDatabase<TContext>(filePathDbCache);
            });

            builder.Services.AddPooledDbContextFactory<TContext>((sp, optionsbuilder) =>
            {
                optionsAction.Invoke(sp, optionsbuilder);

                var interceptor = ActivatorUtilities.CreateInstance<RpcSyncDataInterceptor<TContext>>(sp);

                optionsbuilder.AddInterceptors(interceptor);
            });

            builder.Services.AddHostedService<Nivaes.App.Rpc.Client.EntityFrameworkCore.RpcSyncDataWorker<TContext>>();
          
            return builder;
        }

        //public static async Task<IServiceProvider> InitializeRpcClientAsync(this IServiceProvider serviceProvider)
        //{
        //    ServiceProvider = serviceProvider;

        //    await using (var scope = serviceProvider.CreateAsyncScope())
        //    {
        //        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<RpcSyncDatabaseContext>>();

        //        await using var db = await factory.CreateDbContextAsync();

        //        try
        //        {
        //            await db.Database.MigrateAsync();
        //        }
        //        catch (DbException)
        //        {
        //            await db.Database.EnsureDeletedAsync();

        //            await db.Database.MigrateAsync();
        //        }
        //    }

        //    return serviceProvider;
        //}
    }
}
