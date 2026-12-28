using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.LiteDB;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client.LiteDB;

internal class RpcSyncDataWorker<TContext>(
        SyncClientConfiguration clientConfiguration,
        RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
        TContext context,
        ISyncDataService syncDataService,
        RpcSyncDataSignal signal,
        ILogger<RpcSyncDataWorker<TContext>> logger)
    : Nivaes.App.Rpc.Client.RpcSyncDataWorker<TContext>(clientConfiguration, syncCacheLiteDb, syncDataService, signal, logger)
    where TContext : LiteDBContext
{
    public override async Task SaveDatas(IAsyncEnumerable<SyncData> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);

        logger.LogDebug("Rpc RpcSyncDataWorker.SaveDatas.");

        await foreach (var item in items.WithCancellation(cancellationToken))
        {
            logger.LogTrace("RPC receiving item: {Id}. {EntityType}", item.Id, item.EntityType);

            var dataItem = SerializerModel.Deserialize(item.EntityType, item.Data.Span) as IRpcDataModel
                ?? throw new InvalidOperationException($"Unable to deserialize RPC entity type '{item.EntityType}'.");

            context.Upsert(dataItem);
            logger.LogDebug("RPC received data saved.");
        }
    }
}
