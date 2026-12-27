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
    public async Task InsertIsQueuedForRpcSync()
    {
        SerializerModel.Register<UserDataModel>();

        var builder = Host.CreateApplicationBuilder();
        builder.AddRpcClient<LiteDBContext>(
            new Uri("http://localhost"),
            idRepository: 1,
            idTenant: 1,
            idClient: 1,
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
}