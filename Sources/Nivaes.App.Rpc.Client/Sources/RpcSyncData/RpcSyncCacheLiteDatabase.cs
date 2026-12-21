using LiteDB;

namespace Nivaes.App.Rpc.Client;

public class RpcSyncCacheLiteDatabase : LiteDatabase
{
    public RpcSyncCacheLiteDatabase(string connectionString, BsonMapper? mapper = null) : base(connectionString, mapper)
    {
    }
}
