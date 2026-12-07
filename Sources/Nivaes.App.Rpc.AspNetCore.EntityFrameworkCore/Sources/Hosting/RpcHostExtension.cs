using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddEfcRpcService(this IRpcHostApplicationBuilder builder, uint idRepository)
        {
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, EfcSyncDataServiceProvider>(idRepository);

            return builder;
        }

        public static IEndpointRouteBuilder InitializeMongoRpcServer(this IEndpointRouteBuilder builder)
        {
            //builder.MapGrpcService<EfcSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
