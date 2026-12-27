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

internal class PostgreSQLSyncDataServiceProvider(
    IDocumentStore documentStore,
    ILogger<PostgreSQLSyncDataServiceProvider> logger)
    : Nivaes.App.Rpc.AspNetCore.RpcSyncDataServiceProvider(logger),
    IRpcSyncDataServiceProvider
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();
    private static readonly MethodInfo LoadItemsMethod = typeof(PostgreSQLSyncDataServiceProvider)
        .GetMethod(nameof(LoadItemsAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

    public override async Task GetData(uint idTenant, uint idClient, long lastTimestampTicks,
        IServerStreamWriter<SyncData> responseStream, ILogger logger, CancellationToken cancellationToken)
    {
        using var session = documentStore.QuerySession(idTenant.ToString());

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
                .Invoke(null, [session, lastTimestampTicks, cancellationToken])!;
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

    //public async Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    //{
    //    logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

    //    //var headers = context.RequestHeaders;
    //    //var idTenant = int.Parse(headers.FirstOrDefault(x => x.Key == "id_tenant")!.Value!);
    //    //var idClient = uint.Parse(headers.FirstOrDefault(x => x.Key == "id_client")!.Value!);
    //    using var session = documentStore.LightweightSession(idTenant.ToString());

    //    try
    //    {
    //        while (await datas.MoveNext(context.CancellationToken))
    //        {
    //            var item = datas.Current;
    //            logger.LogTrace($"Send item(SendData):{item.Id}");

    //            var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span)
    //                ?? throw new InvalidOperationException($"Unable to deserialize RPC entity type '{item.EntityType}'.");
    //            session.Store(data);
    //            await session.SaveChangesAsync(context.CancellationToken);

    //            foreach (var channel in Connections)
    //            {
    //                if (channel.Key != idClient)
    //                    await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
    //            }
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
        using var session = documentStore.LightweightSession(idTenant.ToString());
        session.Store(data);
        await session.SaveChangesAsync(cancellationToken);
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
