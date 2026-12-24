using System.Net.Security;
using Google.Protobuf;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client.Sqlite;

internal class RpcSyncDataInterceptor<TContext>(/*IDbContextFactory<RpcSyncDatabaseContext> rpcSyncDbFactory,*/
        RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
        RpcSyncDataSignal rpcSyncSignal, 
        ILogger<RpcSyncDataInterceptor<TContext>> logger) 
    : SaveChangesInterceptor
{
    //private readonly IDbContextFactory<RpcSyncDatabaseContext> _rpcSyncDbFactory;
    //private readonly RpcSyncDataSignal _rpcSyncSignal;
    //private readonly ILogger _logger;

    //public RpcSyncDataInterceptor(/*IDbContextFactory<RpcSyncDatabaseContext> rpcSyncDbFactory,*/
    //    RpcSyncCacheLiteDatabase<TContext> syncCacheLiteDb,
    //    RpcSyncDataSignal signal, ILogger<RpcSyncDataInterceptor<TContext>> logger)
    //{
    //    //_rpcSyncDbFactory = rpcSyncDbFactory;
    //    _rpcSyncSignal = signal;
    //    _logger = logger;
    //}

    #region SavingChanges
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        logger.LogDebug("Rpc SavingChangesAsync");

        if (RpcSyncDataInterceptorScope.IsSuppressed(eventData.Context!.ContextId))
            return result;

        var context = eventData.Context!;

        var changes = GetChanges(context);

        //using var rpcSyncDb = _rpcSyncDbFactory.CreateDbContext();

        foreach (var entry in changes)
        {
            var syncData = CreateSyncData(entry);

            if (syncData is null)
                continue;

            logger.LogTrace($"Rpc buffer {syncData.Id} - {syncData.EntityType} - {syncData.TimeStamp}");

            syncCacheLiteDb.SaveSyncData(syncData);

            //var syncDataItem = rpcSyncDb.SyncDatas.Find(syncData.Id);

            //if (syncDataItem is null)
            //{
            //    rpcSyncDb.SyncDatas.Add(syncData);
            //}
            //else
            //{
            //    rpcSyncDb.Entry(syncDataItem)
            //        .CurrentValues
            //        .SetValues(syncData);
            //}
        }

        //rpcSyncDb.SaveChanges();

        rpcSyncSignal.Signal();

        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Rpc SavingChangesAsync");

        if (RpcSyncDataInterceptorScope.IsSuppressed(eventData.Context!.ContextId))
            return result;

        var context = eventData.Context!;

        var changes = GetChanges(context);

        //await using var rpcSyncDb = await _rpcSyncDbFactory.CreateDbContextAsync(cancellationToken);

        foreach (var entry in changes)
        {
            var syncData = CreateSyncData(entry);

            if (syncData is null)
                continue;

            logger.LogTrace($"Rpc buffer {syncData.Id} - {syncData.EntityType} - {syncData.TimeStamp}");

            syncCacheLiteDb.SaveSyncData(syncData);

            //var syncDataItem = await rpcSyncDb.SyncDatas.FindAsync(syncData.Id, cancellationToken);

            //if (syncDataItem is null)
            //{
            //    await rpcSyncDb.SyncDatas.AddAsync(syncData);
            //}
            //else
            //{
            //    rpcSyncDb.Entry(syncDataItem)
            //        .CurrentValues
            //        .SetValues(syncData);
            //}
        }

        //await rpcSyncDb.SaveChangesAsync(cancellationToken);

        rpcSyncSignal.Signal();

        return await base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }

    private static List<EntityEntry> GetChanges(DbContext context)
    {
        return context.ChangeTracker
            .Entries()
            .Where(x => x.State is
                EntityState.Added or
                EntityState.Modified or
                EntityState.Deleted)
            .ToList();
    }

    private static SyncData? CreateSyncData(EntityEntry entry)
    {
        var item = entry.Entity as IRpcDataModel;

        if (item is null)
            return null;

        item.DateTimeStampTicks = DateTime.UtcNow.Ticks;

        var entityType = SerializerModel.GetIdClass(item.GetType());
        var itemData = SerializerModel.Serialize(entityType, item);

        return new SyncData
        {
            Id = item.Id.ToString("D"),
            Data = ByteString.CopyFrom(itemData),
            EntityType = entityType,
            TimeStampTicks = item.DateTimeStampTicks,
        };
    }
    #endregion
}
