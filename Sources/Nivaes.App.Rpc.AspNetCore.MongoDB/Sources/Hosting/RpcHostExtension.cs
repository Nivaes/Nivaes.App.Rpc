using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Nivaes.App.Rpc.AspNetCore.MongoDB;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class MongoRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddMongoRpcService(
            this IRpcHostApplicationBuilder builder,
            string repositoryName,
            string mongoConnectionName,
            Action<MongoDBStoreOptions>? configureStoreOptions = null)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            builder.AddMongoDBClient(connectionName: mongoConnectionName);

            var storeOptions = new MongoDBStoreOptions();
            configureStoreOptions?.Invoke(storeOptions);

            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider>(idRepository, (services, _) =>
                new MongoDBRpcSyncDataServiceProvider(
                    services.GetRequiredService<IMongoClient>(),
                    services.GetRequiredService<ILogger<MongoDBRpcSyncDataServiceProvider>>(),
                    storeOptions));

            return builder;
        }

        public static IEndpointRouteBuilder InitializeMongoRpcServer(this IEndpointRouteBuilder builder)
        {
            //builder.MapGrpcService<MongoSyncDataService>().EnableGrpcWeb();

            return builder;
        }
    }
}
