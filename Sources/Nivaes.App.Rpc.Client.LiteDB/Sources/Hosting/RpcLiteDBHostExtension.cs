using System.Data.Common;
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
           Action<IServiceProvider> optionsAction)
            where TContext : LiteDBContext
        {
            return AddRpcClient<TContext>(builder, url, repositoryName.RepositoryHash(), idTenant, idClient, optionsAction);
        }

        public static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            Uri url,
            uint idRepository,
            uint idTenant,
            uint idClient,
            Action<IServiceProvider> optionsAction)
            where TContext : LiteDBContext
        {
            RpcHostExtension.AddRpcClient(builder, url, idRepository, idTenant, idClient);

            //builder.Services.AddPooledDbContextFactory<TContext>((sp, optionsbuilder) =>
            //{
            //    optionsAction.Invoke(sp, optionsbuilder);

            //    var interceptor = ActivatorUtilities.CreateInstance<RpcSyncDataInterceptor>(sp);

            //    optionsbuilder.AddInterceptors(interceptor);
            //});

            //builder.Services.AddPooledDbContextFactory<RpcSyncDatabaseContext>(options =>
            //{
            //    options.UseSqlite("Data Source=syncache.db");
            //});

            //builder.Services.AddSingleton<GrpcChannel>(sp =>
            //{
            //    return GrpcChannel.ForAddress(url, new GrpcChannelOptions
            //    {
            //        HttpHandler = new SocketsHttpHandler
            //        {
            //            KeepAlivePingDelay = TimeSpan.FromSeconds(30),
            //            KeepAlivePingTimeout = TimeSpan.FromSeconds(10),
            //            EnableMultipleHttp2Connections = true
            //        }
            //    });
            //});

            //builder.Services.AddSingleton<ISyncDataService>(sp =>
            //{
            //    var channel = sp.GetRequiredService<GrpcChannel>();

            //    return new GrpcSyncDataServiceClient(channel);
            //});

            //builder.Services.AddSingleton<RpcSyncDataSignal>();
            //builder.Services.AddHostedService<RpcSyncDataWorker<TContext>>();
            //builder.Services.AddSingleton<SyncClientConfiguration>(
            //    new SyncClientConfiguration
            //    {
            //        IdClient = idClient,
            //        IdTenant = idTenant,
            //        IdRepository = idRepository
            //    }
            //);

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
