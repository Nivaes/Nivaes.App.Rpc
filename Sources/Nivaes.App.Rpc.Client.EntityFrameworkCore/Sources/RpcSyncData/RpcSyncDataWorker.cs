using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client.EntityFrameworkCore;

internal class RpcSyncDataWorker<TContext>(
        SyncClientConfiguration clientConfiguration,
        RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
        IDbContextFactory<TContext> dbFactory,
        ISyncDataService syncDataService,
        RpcSyncDataSignal signal,
        ILogger<RpcSyncDataWorker<TContext>> logger)
    : Nivaes.App.Rpc.Client.RpcSyncDataWorker<TContext>(clientConfiguration, syncCacheLiteDb, syncDataService, signal, logger)
    where TContext : DbContext
{
    public override async Task SaveDatas(IAsyncEnumerable<SyncData> items, CancellationToken cancellationToken)
    {
        logger.LogDebug("Rpc RpcSyncDataWorker.SaveDatas.");

        await foreach (var item in items.WithCancellation(cancellationToken))
        {
            logger.LogTrace($"RPC receiving item: {item.Id} . {item.EntityType}");

            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

            //if (!Singleton<RpcDataModelsTypeContainer>.Instance.RpcDataModelsType.TryGetValue(item.EntityType, out var syncDataType))
            //{
            //    logger.LogError($"The type {item.EntityType} not register.");
            //    continue;
            //}

            var dataItem = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span);

            await db.UpdateItemAsync(dataItem!);

            using (RpcSyncDataInterceptorScope.Suppress(db.ContextId))
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            logger.LogDebug("Rpc Reciving saving");
        }
    }
}
