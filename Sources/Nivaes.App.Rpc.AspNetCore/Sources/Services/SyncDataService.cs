using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Nivaes.App.Rpc.Protocol;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.AspNetCore.Server;

internal sealed class SyncDataService(IMongoClient mongoClient, ILogger<SyncDataService> logger)
    : global::Nivaes.App.Rpc.Protocol.SyncDataService.SyncDataServiceBase
{
    private const string CollectionName = "Items";
    private static readonly ConcurrentDictionary<int, Channel<SyncData>> Connections = new();

    #region Connect
    public override async Task Connect(
        SyncConnectionRequestMessage request,
        IServerStreamWriter<SyncDataMessage> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc connect");

        var channel = Channel.CreateUnbounded<SyncData>();

        Connections[request.IdClient] = channel;

        try
        {
            await foreach (var message in ReadMessages(channel.Reader, context.CancellationToken))
            {
                await responseStream.WriteAsync(ToMessage(message));
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("Rpc connect cancelled");
        }
        finally
        {
            Connections.TryRemove(request.IdClient, out _);
            logger.LogInformation("Connection closed: {ClientId}", request.IdClient);
        }
    }

    private async IAsyncEnumerable<SyncData> ReadMessages(ChannelReader<SyncData> reader, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var message in reader.ReadAllAsync(cancellationToken))
        {
            logger.LogTrace($"Send item (Connect): {message.Id}");
            yield return message;
        }
    }
    #endregion

    public override async Task GetData(
        SyncDataRequestMessage request,
        IServerStreamWriter<SyncDataMessage> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc GetData");

        var database = mongoClient.GetDatabase($"Db-{request.IdTenant}");
        var collection = database.GetCollection<MongoDocument>(CollectionName);

        var filter = Builders<MongoDocument>.Filter.And(
                Builders<MongoDocument>.Filter.Lte(x => x.TimeStampTicks, request.LastTimestampTicks)
            );
        var findOptions = new FindOptions<MongoDocument>
        {
            BatchSize = 100,
            Sort = Builders<MongoDocument>.Sort.Ascending(nameof(MongoDocument.TimeStampTicks))
        };

        using var syncDatas = await collection
            .FindAsync(filter, findOptions, context.CancellationToken);

        while (await syncDatas.MoveNextAsync(context.CancellationToken))
        {
            foreach (var syncData in syncDatas.Current)
            {
                var type = syncData.DataItem!.GetType();
                var idClass = SerializerModel.GetIdClass(type);
                var data = SerializerModel.Serialize(type, syncData.DataItem);

                await responseStream.WriteAsync(ToMessage(new SyncData
                {
                    Id = syncData.Id,
                    EntityType = idClass,
                    Data = data.ToArray(),
                    TimeStampTicks = syncData.TimeStampTicks
                }));
            }
        }
    }

    public override async Task<SyncDataResultMessage> SendData(
        IAsyncStreamReader<SyncDataMessage> datas,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc SendData");

        var headers = context.RequestHeaders;
        var idTenant = int.Parse(headers.FirstOrDefault(x => x.Key == "idtenant")!.Value!);
        var idUser = int.Parse(headers.FirstOrDefault(x => x.Key == "idclient")!.Value!);

        var database = mongoClient.GetDatabase($"Db-{idTenant}");
        var collection = database.GetCollection<MongoDocument>(CollectionName);

        try
        {
            while (await datas.MoveNext(context.CancellationToken))
            {
                var item = FromMessage(datas.Current);
                logger.LogTrace($"Send item(SendData):{item.Id}");

                //if (!Singleton<RpcDataModelsTypeContainer>.Instance.RpcDataModelsType.TryGetValue(item.EntityType, out var syncDataType))
                //{
                //    logger.LogError($"The type {item.EntityType} not register.");
                //    continue;
                //}

                await Task.WhenAll(
                    Task.Run(async () =>
                    {
                        foreach (var channel in Connections)
                        {
                            if (channel.Key != idUser)
                                await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
                        }
                    }),
                    Task.Run(async() =>
                    {
                        var test = new MongoDocument
                        {
                            Id = item.Id,
                            DataItem = (IRpcDataModel?)SerializerModel.Deserialize((uint)item.EntityType, item.Data),
                            TimeStampTicks = item.TimeStampTicks
                        };
                        await collection.InsertOrUpdateOneAsync(test, context.CancellationToken);
                    })
                );
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            return new SyncDataResultMessage
            {
                Success = false
            };
        }

        return new SyncDataResultMessage
        {
            Success = true
        };
    }

    private static SyncDataMessage ToMessage(SyncData data) => new()
    {
        Id = data.Id.ToString("D"),
        EntityType = data.EntityType,
        Data = ByteString.CopyFrom(data.Data),
        TimeStampTicks = data.TimeStampTicks
    };

    private static SyncData FromMessage(SyncDataMessage data) => new()
    {
        Id = Guid.Parse(data.Id),
        EntityType = data.EntityType,
        Data = data.Data.ToByteArray(),
        TimeStampTicks = data.TimeStampTicks
    };
}


