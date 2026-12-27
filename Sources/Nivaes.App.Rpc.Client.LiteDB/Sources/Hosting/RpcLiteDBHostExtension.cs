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
           Uri url,
           string repositoryName,
           uint idTenant,
           uint idClient,
           Action<IServiceProvider, TContext> optionsAction)
           where TContext : LiteDBContext
        {
            return AddRpcClient<TContext>(builder, url, repositoryName.RepositoryHash(), idTenant, idClient, optionsAction);
        }

        public static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            Uri url,
            uint idRepository,
            uint idTenant,
            uint idClient,
            Action<IServiceProvider, TContext> optionsAction)
            where TContext : LiteDBContext
        {
            RpcHostExtension.AddRpcClient(builder, url, idRepository, idTenant, idClient);

            builder.Services.AddSingleton<RpcSyncCacheLiteDatabase<TContext>>(sp =>
            {
                var contextType = typeof(TContext);
                return new RpcSyncCacheLiteDatabase<TContext>($"syncache-{contextType.Name}.db");
            });

            builder.Services.AddSingleton<TContext>(sp =>
            {
                var context = ActivatorUtilities.CreateInstance<TContext>(sp);
                optionsAction(sp, context);
                return context;
            });

            builder.Services.AddHostedService<Nivaes.App.Rpc.Client.LiteDB.RpcSyncDataWorker<TContext>>();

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
