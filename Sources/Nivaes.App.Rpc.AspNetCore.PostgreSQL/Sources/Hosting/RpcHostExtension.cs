using Microsoft.Extensions.DependencyInjection;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddMartenRpcService(this IRpcHostApplicationBuilder builder, string repositoryName)
        {
            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, PostgreSQLSyncDataServiceProvider>(idRepository);

            return builder;
        }
    }
}
