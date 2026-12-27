using System.Collections.Concurrent;
using System.Threading.Channels;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.EntityFrameworkCore;

namespace Nivaes.App.Rpc.AspNetCore;

internal class EfcSyncDataServiceProvider<TDbContext>(
        TDbContext dbContext,
        ILogger<EfcSyncDataServiceProvider<TDbContext>> logger)
    : Nivaes.App.Rpc.AspNetCore.RpcSyncDataServiceProvider(logger),
    IRpcSyncDataServiceProvider
    where TDbContext : DbContext
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    public override async Task GetData(uint idTenant, uint idClient, long lastTimestampTicks,
        IServerStreamWriter<SyncData> responseStream, ILogger logger, CancellationToken cancellationToken)
    {
        var entityTypes = dbContext.Model.GetEntityTypes()
            .Where(entityType => !entityType.IsOwned()
                && typeof(IRpcDataModel).IsAssignableFrom(entityType.ClrType)
                && !HasRpcDataModelBaseType(entityType))
            .Select(entityType => entityType.ClrType)
            .Distinct();

        var items = new List<IRpcDataModel>();
        var queryTrackingBehavior = dbContext.ChangeTracker.QueryTrackingBehavior;
        dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        try
        {
            foreach (var entityType in entityTypes)
            {
                if (cancellationToken.IsCancellationRequested)
                    return;

                var entitySet = dbContext.GetService<IDbSetSource>().Create(dbContext, entityType);
                var entities = (IAsyncEnumerable<IRpcDataModel>)entitySet;
                await foreach (var entity in entities.WithCancellation(cancellationToken))
                {
                    if (entity.DateTimeStampTicks >= lastTimestampTicks)
                        items.Add(entity);
                }
            }
        }
        finally
        {
            dbContext.ChangeTracker.QueryTrackingBehavior = queryTrackingBehavior;
        }

        foreach (var syncData in items
            .OrderBy(item => item.DateTimeStampTicks))
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            await WriteData(syncData, responseStream);
        }
    }

    public override async Task SendData(uint idTenant, uint idClient, IRpcDataModel data, ILogger logger, CancellationToken cancellationToken)
    {
        await dbContext.UpdateItemAsync(data, logger);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static bool HasRpcDataModelBaseType(Microsoft.EntityFrameworkCore.Metadata.IEntityType entityType)
    {
        for (var baseType = entityType.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if (typeof(IRpcDataModel).IsAssignableFrom(baseType.ClrType))
                return true;
        }

        return false;
    }

    private static int GetRequiredIntHeader(ServerCallContext context, string key)
    {
        var value = context.RequestHeaders?.FirstOrDefault(header => header.Key == key)?.Value;
        if (!int.TryParse(value, out var result))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, $"The {key} header is required and must be a valid integer."));
        }

        return result;
    }
}
