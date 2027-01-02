using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Nivaes.App.Rpc.Client.EntityFrameworkCore;

namespace Nivaes.App.Rpc.Client.Hosting
{
    public static class RpcSqliteHostExtension
    {
        internal static IServiceProvider? ServiceProvider;

        private static IHostApplicationBuilder AddRpcClient<TContext>(this IHostApplicationBuilder builder,
            Action<RpcClientOptionsBuilder> configure,
            Action<IServiceProvider, DbContextOptionsBuilder> optionsAction)
            where TContext : DbContext
        {
            var optionsBuilder = new RpcClientOptionsBuilder();
            configure.Invoke(optionsBuilder);
            var options = optionsBuilder.Build();

            RpcHostExtension.AddRpcClient(builder, options);

            builder.Services.AddSingleton<RpcSyncCacheLiteDatabase<TContext>>(sp =>
            {
                return new RpcSyncCacheLiteDatabase<TContext>(options.FilePathDbCache!);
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
