using System.Runtime.CompilerServices;
using Google.Protobuf;
using LiteDB;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.Client;

public class RpcSyncCacheLiteDatabase<TContext> : LiteDatabase
{
    public RpcSyncCacheLiteDatabase(string connectionString, BsonMapper? mapper = null) : base(connectionString, ConfigureMapper(mapper))
    {
    }

    private static BsonMapper ConfigureMapper(BsonMapper? mapper)
    {
        mapper ??= new BsonMapper();
        mapper.RegisterType<ByteString>(
            value => new BsonValue(value.ToByteArray()),
            value => value.IsArray
                ? ByteString.CopyFrom(value.AsArray.Select(item => (byte)item.AsInt32).ToArray())
                : ByteString.CopyFrom(value.AsBinary));

        return mapper;
    }

    public async Task SaveSyncData(SyncData syncData)
    {
        var syncCollection = base.GetCollection<SyncData>();

        var item = syncCollection.FindById(syncData.Id);

        if (item is null)
        {
            syncCollection.Insert(syncData);
        }
        else
        {
            syncCollection.Update(syncData);
        }
    }

    /// <summary>
    /// Get data for buffer database.
    /// </summary>
    /// <param name="cancellationToken">Cancelotion token.</param>
    /// <returns>Enumeble with data of server.</returns>
    public async IAsyncEnumerable<SyncData> SyncGetDatas([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var collectionSync = base.GetCollection<SyncData>();

        foreach (var item in collectionSync.FindAll().ToList())
        {
            if (cancellationToken.IsCancellationRequested)
            {
                yield break;
            }

            yield return item;

            collectionSync.Delete(item.Id);
        }
    }

    private const string keyLastTimestamp = "LastTimestamp";

    public async Task<long> LastTimestampSetting(CancellationToken cancellationToken)
    {
        var collectionSetting = base.GetCollection<SyncSetting>();
        var lastTimestampSetting = collectionSetting.Query().Where(x => x.Key == keyLastTimestamp).FirstOrDefault();

        if (lastTimestampSetting != null)
        {
            long.TryParse(lastTimestampSetting.Value, out var timestamp);
            return timestamp;
        }

        return 0;
    }

    public async Task UpdateLastTimestampSetting(CancellationToken cancellationToken)
    {
        var collectionSetting = base.GetCollection<SyncSetting>();

        collectionSetting.Upsert(new SyncSetting
        {
            Key = keyLastTimestamp,
            Value = DateTime.UtcNow.Ticks.ToString()
        });
    }
}
