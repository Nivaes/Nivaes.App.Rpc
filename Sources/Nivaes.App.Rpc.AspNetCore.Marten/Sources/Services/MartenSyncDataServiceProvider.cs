using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Marten;
using Microsoft.Extensions.Logging;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.AspNetCore;

internal class MartenSyncDataServiceProvider(
    IDocumentStore documentStore,
    ILogger<MartenSyncDataServiceProvider> logger)
    : IRpcSyncDataServiceProvider
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();
    private static readonly MethodInfo LoadItemsMethod = typeof(MartenSyncDataServiceProvider)
        .GetMethod(nameof(LoadItemsAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

    public async Task Connect(SyncConnectionRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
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

    public async Task GetData(SyncDataRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        logger.LogTrace($"RpcGetData: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");

        using var session = documentStore.QuerySession(request.IdTenant.ToString());

        var entityTypes = documentStore.Options.AllKnownDocumentTypes()
            .Select(documentType => documentType.DocumentType)
            .Where(type => type.IsClass
                && !type.IsAbstract
                && typeof(IRpcDataModel).IsAssignableFrom(type))
            .Distinct();

        var items = new List<IRpcDataModel>();
        foreach (var entityType in entityTypes)
        {
            var loadTask = (Task<List<IRpcDataModel>>)LoadItemsMethod
                .MakeGenericMethod(entityType)
                .Invoke(null, [session, request.LastTimestampTicks, context.CancellationToken])!;
            items.AddRange(await loadTask);
        }

        foreach (var syncData in items
            .OrderBy(item => item.DateTimeStampTicks))
        {
            var type = syncData.GetType();
            var idClass = SerializerModel.GetIdClass(type);
            var data = SerializerModel.Serialize(type, syncData);

            await responseStream.WriteAsync(new SyncData
            {
                Id = syncData.Id.ToString("D"),
                EntityType = idClass,
                Data = ByteString.CopyFrom(data),
                TimeStampTicks = syncData.DateTimeStampTicks
            });
        }
    }

    public async Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    {
        logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

        var headers = context.RequestHeaders;
        var idTenant = int.Parse(headers.FirstOrDefault(x => x.Key == "id_tenant")!.Value!);
        var idClient = uint.Parse(headers.FirstOrDefault(x => x.Key == "id_client")!.Value!);
        using var session = documentStore.LightweightSession(idTenant.ToString());

        try
        {
            while (await datas.MoveNext(context.CancellationToken))
            {
                var item = datas.Current;
                logger.LogTrace($"Send item(SendData):{item.Id}");

                var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span)
                    ?? throw new InvalidOperationException($"Unable to deserialize RPC entity type '{item.EntityType}'.");
                session.Store(data);
                await session.SaveChangesAsync(context.CancellationToken);

                foreach (var channel in Connections)
                {
                    if (channel.Key != idClient)
                        await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
                }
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

    private static async Task<List<IRpcDataModel>> LoadItemsAsync<TEntity>(
        IQuerySession session,
        long lastTimestampTicks,
        CancellationToken cancellationToken)
        where TEntity : class, IRpcDataModel
    {
        var entities = await session.Query<TEntity>()
            .Where(entity => entity.DateTimeStampTicks >= lastTimestampTicks)
            .OrderBy(entity => entity.DateTimeStampTicks)
            .ToListAsync(cancellationToken);
        return entities.Cast<IRpcDataModel>().ToList();
    }
}
