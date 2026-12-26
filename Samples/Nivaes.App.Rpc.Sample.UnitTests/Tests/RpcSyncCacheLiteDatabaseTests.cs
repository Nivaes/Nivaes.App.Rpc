using Google.Protobuf;
using LiteDB;
using Nivaes.App.Rpc.Client;

namespace Nivaes.App.Rpc.Sample.Tests;

public class RpcSyncCacheLiteDatabaseTests
{
    [Fact]
    public async Task SyncDataWithByteStringCanBeReadFromLiteDb()
    {
        using var cache = new RpcSyncCacheLiteDatabase<object>("Filename=:memory:");
        var expectedData = new byte[] { 0, 1, 127, 255 };
        await cache.SaveSyncData(new SyncData
        {
            Id = "sync-data-id",
            Data = ByteString.CopyFrom(expectedData)
        });

        SyncData? actual = null;
        await foreach (var item in cache.SyncGetDatas(CancellationToken.None))
        {
            actual = item;
            break;
        }

        Assert.NotNull(actual);
        Assert.Equal(expectedData, actual.Data.ToByteArray());
    }

    [Fact]
    public async Task UpdatingTimestampWhileSyncDataEnumerationIsPausedDoesNotLockRecursively()
    {
        using var cache = new RpcSyncCacheLiteDatabase<object>("Filename=:memory:");
        await cache.SaveSyncData(new SyncData { Id = "sync-data-id" });
        await using var enumerator = cache.SyncGetDatas(CancellationToken.None).GetAsyncEnumerator();

        Assert.True(await enumerator.MoveNextAsync());

        await cache.UpdateLastTimestampSetting(CancellationToken.None);

        Assert.True(await cache.LastTimestampSetting(CancellationToken.None) > 0);
    }

    [Fact]
    public async Task LegacySyncDataByteArrayCanBeReadFromLiteDb()
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
        var connectionString = $"Filename={fileName}";
        var expectedData = new byte[] { 0, 1, 127, 255 };

        try
        {
            using (var legacyDatabase = new LiteDatabase(connectionString))
            {
                legacyDatabase.GetCollection<SyncData>().Insert(new SyncData
                {
                    Id = "legacy-sync-data-id",
                    Data = ByteString.CopyFrom(expectedData)
                });
            }

            using var cache = new RpcSyncCacheLiteDatabase<object>(connectionString);
            SyncData? actual = null;
            await foreach (var item in cache.SyncGetDatas(CancellationToken.None))
            {
                actual = item;
                break;
            }

            Assert.NotNull(actual);
            Assert.Equal(expectedData, actual.Data.ToByteArray());
        }
        finally
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
        }
    }
}
