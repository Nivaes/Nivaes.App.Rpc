using System.Collections.Concurrent;
using System.Threading.Channels;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Nivaes.App.Rpc.AspNetCore.MongoDB;

namespace Nivaes.App.Rpc.AspNetCore;

internal class MongoRpcSyncDataServiceProvider(
        IMongoClient mongoClient, 
        ILogger<MongoRpcSyncDataServiceProvider> logger)
    : Nivaes.App.Rpc.AspNetCore.RpcSyncDataServiceProvider(logger),
    IRpcSyncDataServiceProvider
{
    private const string CollectionName = "Items";
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    public override async Task GetData(uint idTenant, uint idClient, long lastTimestampTicks,
        IServerStreamWriter<SyncData> responseStream, ILogger logger, CancellationToken cancellationToken)
    {
        var database = mongoClient.GetDatabase($"Db-{idTenant}");
        var collection = database.GetCollection<MongoDocument>(CollectionName);

        var filter = Builders<MongoDocument>.Filter.And(
                Builders<MongoDocument>.Filter.Lte(x => x.TimeStampTicks, lastTimestampTicks)
            );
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

    public override async Task SendData(uint idTenant, uint idClient, IRpcDataModel data, ILogger logger, CancellationToken cancellationToken)
    {
       var database = mongoClient.GetDatabase($"Db-{idTenant}");
        var collection = database.GetCollection<MongoDocument>(CollectionName);

        var document = new MongoDocument
        {
            Id = data.Id,
            DataItem = data,
            TimeStampTicks = data.DateTimeStampTicks
        };
        await collection.InsertOrUpdateOneAsync(document, cancellationToken);
    }
}
