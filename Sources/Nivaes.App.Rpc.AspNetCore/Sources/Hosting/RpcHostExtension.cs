using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.AspNetCore.Sources.Services;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class RpcHostExtension
    {
        internal static IServiceProvider? ServiceProvider;

        public static IRpcHostApplicationBuilder AddRpcService(this IHostApplicationBuilder builder, string mongoConnectionName)  
        {
            //builder.AddMongoDBClient(connectionName: mongoConnectionName);
            builder.Services.AddGrpc();

            return new RpcHostApplicationBuilder(builder);
        }

        public static IEndpointRouteBuilder InitializeRpcServer(this IEndpointRouteBuilder builder)
        {
            //BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            //ServiceProvider = builder.ServiceProvider;

            builder.MapGrpcService<RpcEchoService>().EnableGrpcWeb();
            //builder.MapGrpcService<SyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
