using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Nivaes.App.Rpc.AspNetCore.MongoDB;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.AspNetCore;

internal class MongoRpcSyncDataServiceProvider(IMongoClient mongoClient, ILogger<MongoRpcSyncDataServiceProvider> logger)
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
                var type = syncData.DataItem!.GetType();
                var idClass = SerializerModel.GetIdClass(type);
                var data = SerializerModel.Serialize(type, syncData.DataItem);

                await responseStream.WriteAsync(new SyncData
                {
                    Id = syncData.Id.ToString("D"),
                    EntityType = idClass,
                    Data = ByteString.CopyFrom(data),
                    TimeStampTicks = syncData.TimeStampTicks
                });
            }
        }
    }

    //async Task<SyncDataResult> IRpcSyncDataServiceProvider.SendData(
    //    IAsyncStreamReader<SyncData> datas,
    //    ServerCallContext context)
    //{
    //    logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

    //    var headers = context.RequestHeaders;
    //    var idTenant = int.Parse(headers.FirstOrDefault(x => x.Key == "id_tenant")!.Value!);
    //    var idClient = int.Parse(headers.FirstOrDefault(x => x.Key == "id_client")!.Value!);

    //    var database = mongoClient.GetDatabase($"Db-{idTenant}");
    //    var collection = database.GetCollection<MongoDocument>(CollectionName);

    //    try
    //    {
    //        while (await datas.MoveNext(context.CancellationToken))
    //        {
    //            var item = datas.Current;
    //            logger.LogTrace($"Send item(SendData):{item.Id}");

    //            await Task.WhenAll(
    //                Task.Run(async () =>
    //                {
    //                    foreach (var channel in Connections)
    //                    {
    //                        if (channel.Key != idClient)
    //                            await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
    //                    }
    //                }),
    //                Task.Run(async () =>
    //                {
    //                    var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span);

    //                    var test = new MongoDocument
    //                    {
    //                        Id = Guid.Parse(item.Id),
    //                        DataItem = data,
    //                        TimeStampTicks = item.TimeStampTicks
    //                    };
    //                    await collection.InsertOrUpdateOneAsync(test, context.CancellationToken);
    //                })
    //            );
    //        }
    //    }
    //    catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
    //    {
    //        return new SyncDataResult
    //        {
    //            Success = false
    //        };
    //    }

    //    return new SyncDataResult
    //    {
    //        Success = true
    //    };
    //}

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
