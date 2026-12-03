using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Client.RpcSyncData;
using Nivaes.App.RPC.Client;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Client
{
    internal class RpcSyncDataInterceptor : SaveChangesInterceptor
    {
        private readonly IDbContextFactory<RpcSyncDatabaseContext> _rpcSyncDbFactory;
        private readonly RpcSyncDataSignal _rpcSyncSignal;
        private readonly ILogger _logger;

        public RpcSyncDataInterceptor(IDbContextFactory<RpcSyncDatabaseContext> rpcSyncDbFactory,
            RpcSyncDataSignal signal, ILogger<RpcSyncDataInterceptor> logger)
        {
            _rpcSyncDbFactory = rpcSyncDbFactory;
            _rpcSyncSignal = signal;
            _logger = logger;
        }

        public override void SaveChangesCanceled(DbContextEventData eventData)
        {
            System.Diagnostics.Debugger.Break();
            base.SaveChangesCanceled(eventData);
        }

        public override Task SaveChangesCanceledAsync(DbContextEventData eventData, CancellationToken cancellationToken = default)
        {
            System.Diagnostics.Debugger.Break();
            return base.SaveChangesCanceledAsync(eventData, cancellationToken);
        }

        public override void SaveChangesFailed(DbContextErrorEventData eventData)
        {
            System.Diagnostics.Debugger.Break();
            base.SaveChangesFailed(eventData);
        }

        public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
        {
            System.Diagnostics.Debugger.Break();
            return base.SaveChangesFailedAsync(eventData, cancellationToken);
        }

        #region SavingChanges
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            _logger.LogDebug("Rpc SavingChangesAsync");

            if (RpcSyncDataInterceptorScope.IsSuppressed(eventData.Context!.ContextId))
                return result;

            var context = eventData.Context!;

            var changes = GetChanges(context);

            using var rpcSyncDb = _rpcSyncDbFactory.CreateDbContext();

            foreach (var entry in changes)
            {
                var syncData = CreateSyncData(entry);

                if (syncData is null)
                    continue;

                _logger.LogTrace($"Rpc buffer {syncData.Id} - {syncData.EntityType} - {syncData.TimeStamp}");

                var syncDataItem = rpcSyncDb.SyncDatas.Find(syncData.Id);

                if (syncDataItem is null)
                {
                    rpcSyncDb.SyncDatas.Add(syncData);
                }
                else
                {
                    rpcSyncDb.Entry(syncDataItem)
                        .CurrentValues
                        .SetValues(syncData);
                }
            }

            rpcSyncDb.SaveChanges();

            _rpcSyncSignal.Signal();

            return base.SavingChanges(eventData, result);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("Rpc SavingChangesAsync");

            if (RpcSyncDataInterceptorScope.IsSuppressed(eventData.Context!.ContextId))
                return result;

            var context = eventData.Context!;

            var changes = GetChanges(context);

            await using var rpcSyncDb = await _rpcSyncDbFactory.CreateDbContextAsync(cancellationToken);

            foreach (var entry in changes)
            {
                var syncData = CreateSyncData(entry);

                if (syncData is null)
                    continue;

                _logger.LogTrace($"Rpc buffer {syncData.Id} - {syncData.EntityType} - {syncData.TimeStamp}");

                var syncDataItem = await rpcSyncDb.SyncDatas.FindAsync(syncData.Id, cancellationToken);
                
                if (syncDataItem is null)
                {
                    await rpcSyncDb.SyncDatas.AddAsync(syncData);
                }
                else
                {
                    rpcSyncDb.Entry(syncDataItem)
                        .CurrentValues
                        .SetValues(syncData);
                }
            }

            await rpcSyncDb.SaveChangesAsync(cancellationToken);

            _rpcSyncSignal.Signal();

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
            var itemData = SerializerModel.Serialize(item.GetType(), item);

            return new SyncData
            {
                Id = item.Id,
                Data = itemData.ToArray(),
                EntityType = entityType,
                TimeStampTicks = item.DateTimeStampTicks,
            };
        }
        #endregion

        public override InterceptionResult ThrowingConcurrencyException(ConcurrencyExceptionEventData eventData, InterceptionResult result)
        {
            System.Diagnostics.Debugger.Break();
            return base.ThrowingConcurrencyException(eventData, result);
        }

        public override ValueTask<InterceptionResult> ThrowingConcurrencyExceptionAsync(ConcurrencyExceptionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            System.Diagnostics.Debugger.Break();
            return base.ThrowingConcurrencyExceptionAsync(eventData, result, cancellationToken);
        }
    }
}
