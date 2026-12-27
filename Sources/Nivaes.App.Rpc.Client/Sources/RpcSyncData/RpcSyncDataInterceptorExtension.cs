using Google.Protobuf;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client;

internal class RpcSyncDataInterceptorExtension
{
    public static SyncData? CreateSyncData(IRpcDataModel entry)
    {
        if (entry is null)
            return null;

        entry.DateTimeStampTicks = DateTime.UtcNow.Ticks;

        var entityType = SerializerModel.GetIdClass(entry.GetType());
        var itemData = SerializerModel.Serialize(entityType, entry);

        return new SyncData
        {
            Id = entry.Id.ToString("D"),
            Data = ByteString.CopyFrom(itemData),
            EntityType = entityType,
            TimeStampTicks = entry.DateTimeStampTicks,
        };
    }
}
