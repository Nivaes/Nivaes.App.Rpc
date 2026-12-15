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
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            builder.AddMongoDBClient(connectionName: mongoConnectionName);
            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, MongoRpcSyncDataServiceProvider>(idRepository);

            return builder;
        }

        public static IEndpointRouteBuilder InitializeMongoRpcServer(this IEndpointRouteBuilder builder)
        {
            //builder.MapGrpcService<MongoSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
