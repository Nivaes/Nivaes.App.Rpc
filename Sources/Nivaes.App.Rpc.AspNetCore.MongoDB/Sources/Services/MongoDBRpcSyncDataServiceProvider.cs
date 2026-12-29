using System.Collections.Concurrent;
using System.Threading.Channels;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Nivaes.App.Rpc.AspNetCore.MongoDB;

namespace Nivaes.App.Rpc.AspNetCore;

internal class MongoDBRpcSyncDataServiceProvider(
        IMongoClient mongoClient, 
        ILogger<MongoDBRpcSyncDataServiceProvider> logger,
        MongoDBStoreOptions storeOptions)
    : Nivaes.App.Rpc.AspNetCore.RpcSyncDataServiceProvider(logger),
    IRpcSyncDataServiceProvider
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    public override async Task GetData(uint idTenant, uint idClient, long lastTimestampTicks,
        IServerStreamWriter<SyncData> responseStream, ILogger logger, CancellationToken cancellationToken)
    {
        var database = mongoClient.GetDatabase($"Db-{idTenant}");
        using var collectionNames = await database.ListCollectionNamesAsync(cancellationToken: cancellationToken);

        while (await collectionNames.MoveNextAsync(cancellationToken))
        {
            foreach (var collectionName in collectionNames.Current)
            {
                var collection = database.GetCollection<MongoDocument>(collectionName);
                var filter = Builders<MongoDocument>.Filter.And(
                    Builders<MongoDocument>.Filter.Lte(x => x.TimeStampTicks, lastTimestampTicks),
                    Builders<MongoDocument>.Filter.Exists(x => x.DataItem));
                var findOptions = new FindOptions<MongoDocument>
                {
                    BatchSize = 100,
                    Sort = Builders<MongoDocument>.Sort.Ascending(nameof(MongoDocument.TimeStampTicks))
                };

                using var syncDatas = await collection.FindAsync(filter, findOptions, cancellationToken);

                while (await syncDatas.MoveNextAsync(cancellationToken))
                {
                    foreach (var syncData in syncDatas.Current)
                    {
                        await WriteData(syncData.DataItem!, responseStream);
                    }
                }
            }
        }
    }

    public override async Task SendData(uint idTenant, uint idClient, IRpcDataModel data, ILogger logger, CancellationToken cancellationToken)
    {
       var database = mongoClient.GetDatabase($"Db-{idTenant}");
        var collection = database.GetCollection<MongoDocument>(storeOptions.GetCollectionName(data.GetType()));

        var document = new MongoDocument
        {
            Id = data.Id,
            DataItem = data,
            TimeStampTicks = data.DateTimeStampTicks
        };
        await collection.InsertOrUpdateOneAsync(document, cancellationToken);
    }
}
