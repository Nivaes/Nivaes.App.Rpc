using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.AspNetCore.Hosting;

namespace Nivaes.App.Rpc.AspNetCore
{
    public static class RpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder RpcService(this IHostApplicationBuilder builder)
        {
            builder.Services.AddGrpc(options =>
            {
                options.EnableDetailedErrors = builder.Environment.IsDevelopment();
            });
            builder.Services.TryAddScoped<RpcSyncHandlerFactory>();

            return new RpcHostApplicationBuilder(builder);
        }

        public static IEndpointRouteBuilder InitializeRpcServer(this IEndpointRouteBuilder builder)
        {
            //BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            //ServiceProvider = builder.ServiceProvider;

            builder.MapGrpcService<RpcEchoService>().EnableGrpcWeb();
            builder.MapGrpcService<RpcSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
