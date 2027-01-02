using Nivaes.App.Rpc.Sample;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.Client;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.Serializer;
using Nivaes.App.Rpc.Client.LiteDB;

namespace Nivaes.App.Rpc.Sample.Tests;

public class LiteDBContextTests
{
    [Fact]
    public void InsertAndUpdateTimestampAndNotifyForEachPersistedRecord()
    {
        using var context = new LiteDBContext();
        context.UseLiteDB("Filename=:memory:");

        var changes = new List<IRpcDataModel>();
        context.RecordChanged += changes.Add;
        var collection = context.GetCollection<UserDataModel>();
        var user = new UserDataModel
        {
            IdUser = Guid.NewGuid(),
            DateTimeStampTicks = 1
        };

        collection.Insert(user);

        user.DateTimeStampTicks.ShouldBeGreaterThan(1);
        changes.Count.ShouldBe(1);

        user.Name = "Updated";
        user.DateTimeStampTicks = 1;
        collection.Update(user).ShouldBeTrue();

        user.DateTimeStampTicks.ShouldBeGreaterThan(1);
        changes.Count.ShouldBe(2);

        var missingUser = new UserDataModel
        {
            IdUser = Guid.NewGuid(),
            DateTimeStampTicks = 42
        };

        collection.Update(missingUser).ShouldBeFalse();
        missingUser.DateTimeStampTicks.ShouldBe(42);
        changes.Count.ShouldBe(2);
    }

    [Fact]
    public void UpsertRemoteRecordPreservesTimestampWithoutNotifyingLocalChanges()
    {
        using var context = new LiteDBContext();
        context.UseLiteDB("Filename=:memory:");

        var changeCount = 0;
        context.RecordChanged += _ => changeCount++;
        var timestamp = DateTime.UtcNow.Ticks;
        var user = new UserDataModel
        {
            IdUser = Guid.NewGuid(),
            Name = "Received",
            DateTimeStampTicks = timestamp
        };

        context.Upsert(user);

        var savedUser = context.GetCollection<UserDataModel>().FindOne(x => x.IdUser == user.IdUser);
        savedUser.ShouldNotBeNull();
        savedUser.Name.ShouldBe("Received");
        savedUser.DateTimeStampTicks.ShouldBe(timestamp);
        changeCount.ShouldBe(0);
    }

    [Fact]
    public async Task InsertIsQueuedForRpcSync()
    {
        SerializerModel.Register<UserDataModel>();

        var builder = Host.CreateApplicationBuilder();
        builder.AddRpcClient<LiteDBContext>(
            (sp, options) => options
                .UseUrl(new Uri("http://localhost"))
                .UseRepository(1)
                .UseTenant(1)
                .UseClient(1)
                .UseFilePathSyncCache("dbcache.db"),
            (_, context) => context.UseLiteDB("Filename=:memory:"));

        using var host = builder.Build();
        var context = host.Services.GetRequiredService<LiteDBContext>();
        var cache = host.Services.GetRequiredService<RpcSyncCacheLiteDatabase<LiteDBContext>>();
        var user = new UserDataModel { IdUser = Guid.NewGuid() };

        context.GetCollection<UserDataModel>().Insert(user);

        SyncData? syncData = null;
        await foreach (var item in cache.SyncGetDatas(CancellationToken.None))
        {
            if (item.Id == user.Id.ToString("D"))
                syncData = item;
        }

        syncData.ShouldNotBeNull();
        syncData.Id.ShouldBe(user.Id.ToString("D"));
        syncData.TimeStampTicks.ShouldBe(user.DateTimeStampTicks);
    }

    [Fact]
    public async Task SaveDatasPersistsReceivedRecordInLiteDB()
    {
        SerializerModel.Register<UserDataModel>();

        var builder = Host.CreateApplicationBuilder();
        builder.AddRpcClient<LiteDBContext>(
            (sp, options) => options
                .UseUrl(new Uri("http://localhost"))
                .UseRepository(1)
                .UseTenant(1)
                .UseClient(1)
                .UseFilePathSyncCache("dbcache.db"),
            (_, context) => context.UseLiteDB("Filename=:memory:"));

        using var host = builder.Build();
        var context = host.Services.GetRequiredService<LiteDBContext>();
        var worker = host.Services.GetServices<IHostedService>()
            .OfType<Nivaes.App.Rpc.Client.LiteDB.RpcSyncDataWorker<LiteDBContext>>()
            .Single();
        var user = new UserDataModel
        {
            IdUser = Guid.NewGuid(),
            Name = "Received",
            DateTimeStampTicks = DateTime.UtcNow.Ticks
        };
        var entityType = SerializerModel.GetIdClass(user.GetType());
        var syncData = new SyncData
        {
            Id = user.Id.ToString("D"),
            Data = Google.Protobuf.ByteString.CopyFrom(SerializerModel.Serialize(entityType, user)),
            EntityType = entityType,
            TimeStampTicks = user.DateTimeStampTicks
        };

        await worker.SaveDatas(AsAsyncEnumerable(syncData), CancellationToken.None);

        var savedUser = context.GetCollection<UserDataModel>().FindOne(x => x.IdUser == user.IdUser);
        savedUser.ShouldNotBeNull();
        savedUser.Name.ShouldBe("Received");
        savedUser.DateTimeStampTicks.ShouldBe(user.DateTimeStampTicks);
    }

    private static async IAsyncEnumerable<SyncData> AsAsyncEnumerable(SyncData item)
    {
        await Task.Yield();
        yield return item;
    }
}