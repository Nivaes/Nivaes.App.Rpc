using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore;
using Nivaes.App.Rpc;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddEfcRpcService<TDbContext>(this IRpcHostApplicationBuilder builder, string repositoryName)
            where TDbContext : DbContext
        {
            //var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, EfcSyncDataServiceProvider<TDbContext>>(repositoryName);

            return builder;
        }

        public static IEndpointRouteBuilder InitializeMongoRpcServer(this IEndpointRouteBuilder builder)
        {
            //builder.MapGrpcService<EfcSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
