using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.LiteDB;

namespace Nivaes.App.Rpc.Client.LiteDB;

internal class RpcSyncDataWorker<TContext>(
        SyncClientConfiguration clientConfiguration,
        RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
        ISyncDataService syncDataService,
        RpcSyncDataSignal signal,
        ILogger<RpcSyncDataWorker<TContext>> logger)
    : Nivaes.App.Rpc.Client.RpcSyncDataWorker<TContext>(clientConfiguration, syncCacheLiteDb, syncDataService, signal, logger)
    where TContext : LiteDBContext
{
    public override Task SaveDatas(IAsyncEnumerable<SyncData> items, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
