namespace Nivaes.App.Rpc.Client.LiteDB;

internal sealed class LiteDBSyncDataInterceptor<TContext>(
    RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
    RpcSyncDataSignal rpcSyncSignal)
{
    public void OnRecordChanged(IRpcDataModel item)
    {
        var syncData = RpcSyncDataInterceptorExtension.CreateSyncData(item!);

        syncCacheLiteDb.SaveSyncData(syncData!).GetAwaiter().GetResult();
        rpcSyncSignal.Signal();
    }
}