using Microsoft.Extensions.DependencyInjection;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddPostgreDocumentRpcService(this IRpcHostApplicationBuilder builder, string repositoryName)
        {
            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, PostgreDocumentSyncDataServiceProvider>(idRepository);

            return builder;
        }
    }
}
