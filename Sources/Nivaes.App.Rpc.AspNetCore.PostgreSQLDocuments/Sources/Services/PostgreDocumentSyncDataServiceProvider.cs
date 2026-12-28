using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Channels;
using Grpc.Core;
using Marten;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.AspNetCore;

internal class PostgreDocumentSyncDataServiceProvider(
        IDocumentStore documentStore,
        ILogger<PostgreDocumentSyncDataServiceProvider> logger)
    : Nivaes.App.Rpc.AspNetCore.RpcSyncDataServiceProvider(logger),
    IRpcSyncDataServiceProvider
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();
    private static readonly MethodInfo LoadItemsMethod = typeof(PostgreDocumentSyncDataServiceProvider)
        .GetMethod(nameof(LoadItemsAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

    public override async Task GetData(uint idTenant, uint idClient, long lastTimestampTicks,
        IServerStreamWriter<SyncData> responseStream, ILogger logger, CancellationToken cancellationToken)
    {
        using var session = documentStore.QuerySession(idTenant.ToString());

        var entityTypes = documentStore.Options.AllKnownDocumentTypes()
            .Select(documentType => documentType.DocumentType)
            .Where(type => type.IsClass
                && !type.IsAbstract
                && typeof(IRpcDataModel).IsAssignableFrom(type))
            .Distinct();

        var items = new List<IRpcDataModel>();
        foreach (var entityType in entityTypes)
        {
            var loadTask = (Task<List<IRpcDataModel>>)LoadItemsMethod
                .MakeGenericMethod(entityType)
                .Invoke(null, [session, lastTimestampTicks, cancellationToken])!;
            items.AddRange(await loadTask);
        }

        foreach (var syncData in items
            .OrderBy(item => item.DateTimeStampTicks))
        {
            await WriteData(syncData, responseStream);
        }
    }

    public override async Task SendData(uint idTenant, uint idClient, IRpcDataModel data, ILogger logger, CancellationToken cancellationToken)
    {
        using var session = documentStore.LightweightSession(idTenant.ToString());
        session.StoreObjects([data]);
        await session.SaveChangesAsync(cancellationToken);
    }

    private static async Task<List<IRpcDataModel>> LoadItemsAsync<TEntity>(
        IQuerySession session,
        long lastTimestampTicks,
        CancellationToken cancellationToken)
        where TEntity : class, IRpcDataModel
    {
        var entities = await session.Query<TEntity>()
            .Where(entity => entity.DateTimeStampTicks >= lastTimestampTicks)
            .OrderBy(entity => entity.DateTimeStampTicks)
            .ToListAsync(cancellationToken);
        return entities.Cast<IRpcDataModel>().ToList();
    }
}
