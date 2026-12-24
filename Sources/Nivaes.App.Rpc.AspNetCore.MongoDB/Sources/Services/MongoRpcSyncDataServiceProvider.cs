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
    : IRpcSyncDataServiceProvider
{
    private const string CollectionName = "Items";
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    #region Connect
    async Task IRpcSyncDataServiceProvider.Connect(
        SyncConnectionRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
    {
        logger.LogTrace($"Rpc Connect: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");

        var channel = Channel.CreateUnbounded<SyncData>();

        Connections[request.IdClient] = channel;

        try
        {
            await foreach (var message in ReadMessages(channel.Reader, context.CancellationToken))
            {
                await responseStream.WriteAsync(message);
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

    async Task IRpcSyncDataServiceProvider.GetData(
        SyncDataRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
    {
        logger.LogTrace($"RpcGetData: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");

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

        using var syncDatas = await collection.FindAsync(filter, findOptions, context.CancellationToken);

        while (await syncDatas.MoveNextAsync(context.CancellationToken))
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

    async Task<SyncDataResult> IRpcSyncDataServiceProvider.SendData(
        IAsyncStreamReader<SyncData> datas,
        ServerCallContext context)
    {
        logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

        var headers = context.RequestHeaders;
        var idTenant = int.Parse(headers.FirstOrDefault(x => x.Key == "id_tenant")!.Value!);
        var idClient = int.Parse(headers.FirstOrDefault(x => x.Key == "id_client")!.Value!);

        var database = mongoClient.GetDatabase($"Db-{idTenant}");
        var collection = database.GetCollection<MongoDocument>(CollectionName);

        try
        {
            while (await datas.MoveNext(context.CancellationToken))
            {
                var item = datas.Current;
                logger.LogTrace($"Send item(SendData):{item.Id}");

                await Task.WhenAll(
                    Task.Run(async () =>
                    {
                        foreach (var channel in Connections)
                        {
                            if (channel.Key != idClient)
                                await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
                        }
                    }),
                    Task.Run(async () =>
                    {
                        var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span);

                        var test = new MongoDocument
                        {
                            Id = Guid.Parse(item.Id),
                            DataItem = data,
                            TimeStampTicks = item.TimeStampTicks
                        };
                        await collection.InsertOrUpdateOneAsync(test, context.CancellationToken);
                    })
                );
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            return new SyncDataResult
            {
                Success = false
            };
        }

        return new SyncDataResult
        {
            Success = true
        };
    }
}
