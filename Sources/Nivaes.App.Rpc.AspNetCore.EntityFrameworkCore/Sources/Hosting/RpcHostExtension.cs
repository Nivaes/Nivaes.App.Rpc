using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddEfcRpcService<TDbContext>(this IRpcHostApplicationBuilder builder, uint idRepository)
            where TDbContext : DbContext
        {
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, EfcSyncDataServiceProvider<TDbContext>>(idRepository);

            return builder;
        }

        public static IEndpointRouteBuilder InitializeMongoRpcServer(this IEndpointRouteBuilder builder)
        {
            //builder.MapGrpcService<EfcSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
