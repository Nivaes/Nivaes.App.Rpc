using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.Client.Sqlite;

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
}
