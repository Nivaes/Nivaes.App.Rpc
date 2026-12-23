using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddEfcRpcService<TDbContext>(this IRpcHostApplicationBuilder builder, string repositoryName)
            where TDbContext : DbContext
        {
            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, EfcSyncDataServiceProvider<TDbContext>>(idRepository);

            return builder;
        }
    }
}
