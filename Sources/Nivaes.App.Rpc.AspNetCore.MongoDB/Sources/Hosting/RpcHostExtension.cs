using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Nivaes.App.Rpc.AspNetCore.MongoDB;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class MongoRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddMongoRpcService(this IRpcHostApplicationBuilder builder, string repositoryName, string mongoConnectionName)
        {
            builder.AddMongoDBClient(connectionName: mongoConnectionName);
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, MongoRpcSyncDataServiceProvider>(repositoryName);

            return builder;
        }

        public static IEndpointRouteBuilder InitializeMongoRpcServer(this IEndpointRouteBuilder builder)
        {
            //BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            //builder.MapGrpcService<MongoSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
