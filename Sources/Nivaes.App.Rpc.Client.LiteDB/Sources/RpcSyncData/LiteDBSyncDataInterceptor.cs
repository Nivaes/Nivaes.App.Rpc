using Google.Protobuf;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client.LiteDB;

internal sealed class LiteDBSyncDataInterceptor<TContext>(
    RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
    RpcSyncDataSignal rpcSyncSignal)
{
    public void OnRecordChanged(IRpcDataModel item)
    {
        //var entityType = SerializerModel.GetIdClass(item.GetType());
        //var itemData = SerializerModel.Serialize(entityType, item);
        //var syncData = new SyncData
        //{
        //    Id = item.Id.ToString("D"),
        //    Data = ByteString.CopyFrom(itemData),
        //    EntityType = entityType,
        //    TimeStampTicks = item.DateTimeStampTicks
        //};

        var syncData = RpcSyncDataInterceptorExtension.CreateSyncData(item!);

        syncCacheLiteDb.SaveSyncData(syncData!).GetAwaiter().GetResult();
        rpcSyncSignal.Signal();
    }
}