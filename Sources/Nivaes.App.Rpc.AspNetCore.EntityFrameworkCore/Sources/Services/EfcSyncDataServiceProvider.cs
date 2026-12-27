using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.EntityFrameworkCore;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.AspNetCore;

internal class EfcSyncDataServiceProvider<TDbContext>(
    TDbContext dbContext,
    ILogger<EfcSyncDataServiceProvider<TDbContext>> logger)
    : Nivaes.App.Rpc.AspNetCore.RpcSyncDataServiceProvider(logger),
    IRpcSyncDataServiceProvider
    where TDbContext : DbContext
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();
    private static readonly MethodInfo LoadItemsMethod = typeof(EfcSyncDataServiceProvider<TDbContext>)
        .GetMethod(nameof(LoadItemsAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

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
        foreach (var entityType in entityTypes)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            var loadTask = (Task<List<IRpcDataModel>>)LoadItemsMethod
                .MakeGenericMethod(entityType)
                .Invoke(null, [dbContext, lastTimestampTicks, cancellationToken])!;
            items.AddRange(await loadTask);
        }

        foreach (var syncData in items
            .OrderBy(item => item.DateTimeStampTicks))
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            var type = syncData.GetType();
            var idClass = SerializerModel.GetIdClass(type);
            var data = SerializerModel.Serialize(type, syncData);

            await responseStream.WriteAsync(new SyncData
            {
                Id = syncData.Id.ToString("D"),
                EntityType = idClass,
                Data = ByteString.CopyFrom(data),
                TimeStampTicks = syncData.DateTimeStampTicks
            });
        }
    }

    //public async Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    //{
    //    logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

    //    //var idTenant = GetRequiredIntHeader(context, "id_tenant");
    //    //var idClient = GetRequiredIntHeader(context, "id_client");

    //    try
    //    {
    //        while (await datas.MoveNext(context.CancellationToken))
    //        {
    //            var item = datas.Current;
    //            logger.LogTrace($"Send item(SendData):{item.Id}");

    //            var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span)
    //                ?? throw new InvalidOperationException($"Unable to deserialize RPC entity type '{item.EntityType}'.");
    //            await dbContext.UpdateItemAsync(data, logger);

    //            await dbContext.SaveChangesAsync();

    //            foreach (var channel in Connections)
    //            {
    //                if (channel.Key != idClient)
    //                    await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
    //            }
    //        }
    //    }
    //    catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
    //    {
    //        return new SyncDataResult
    //        {
    //            Success = false
    //        };
    //    }

    //    return new SyncDataResult
    //    {
    //        Success = true
    //    };
    //}

    public override async Task SendData(uint idTenant, uint idClient, IRpcDataModel data, ILogger logger, CancellationToken cancellationToken)
    {
        await dbContext.UpdateItemAsync(data, logger);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task<List<IRpcDataModel>> LoadItemsAsync<TEntity>(
        TDbContext dbContext,
        long lastTimestampTicks,
        CancellationToken cancellationToken)
        where TEntity : class, IRpcDataModel
    {
        var entities = await dbContext.Set<TEntity>()
            .AsNoTracking()
            .Where(entity => EF.Property<long>(entity, nameof(IRpcDataModel.DateTimeStampTicks)) >= lastTimestampTicks)
            .OrderBy(entity => EF.Property<long>(entity, nameof(IRpcDataModel.DateTimeStampTicks)))
            .ToListAsync(cancellationToken);
        return entities.Cast<IRpcDataModel>().ToList();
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
