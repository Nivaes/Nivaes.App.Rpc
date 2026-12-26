using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.AspNetCore;

internal class EfcSyncDataServiceProvider<TDbContext>(
    TDbContext dbContext,
    ILogger<EfcSyncDataServiceProvider<TDbContext>> logger)
    : IRpcSyncDataServiceProvider
    where TDbContext : DbContext
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();
    private static readonly MethodInfo LoadItemsMethod = typeof(EfcSyncDataServiceProvider<TDbContext>)
        .GetMethod(nameof(LoadItemsAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

    public async Task Connect(SyncConnectionRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        logger.LogTrace($"Rpc Connect: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");

        var channel = Channel.CreateUnbounded<SyncData>();

        Connections[request.IdClient] = channel;

        try
        {
            await foreach (var message in ReadMessages(channel.Reader, context.CancellationToken))
            {
                await responseStream.WriteAsync(message);
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("Rpc connect cancelled");
        }
        finally
        {
            Connections.TryRemove(request.IdClient, out _);
            logger.LogInformation("Connection closed: {ClientId}", request.IdClient);
        }
    }

    private async IAsyncEnumerable<SyncData> ReadMessages(ChannelReader<SyncData> reader, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var message in reader.ReadAllAsync(cancellationToken))
        {
            logger.LogTrace($"Send item (Connect): {message.Id}");
            yield return message;
        }
    }

    public async Task GetData(SyncDataRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        logger.LogTrace($"RpcGetData: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");

        var entityTypes = dbContext.Model.GetEntityTypes()
            .Where(entityType => !entityType.IsOwned()
                && typeof(IRpcDataModel).IsAssignableFrom(entityType.ClrType)
                && !HasRpcDataModelBaseType(entityType))
            .Select(entityType => entityType.ClrType)
            .Distinct();

        var items = new List<IRpcDataModel>();
        foreach (var entityType in entityTypes)
        {
            if (context.CancellationToken.IsCancellationRequested)
                return;

            var loadTask = (Task<List<IRpcDataModel>>)LoadItemsMethod
                .MakeGenericMethod(entityType)
                .Invoke(null, [dbContext, request.LastTimestampTicks, context.CancellationToken])!;
            items.AddRange(await loadTask);
        }

        foreach (var syncData in items
            .OrderBy(item => item.DateTimeStampTicks))
        {
            if (context.CancellationToken.IsCancellationRequested)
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

    public async Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    {
        logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

        var idTenant = GetRequiredIntHeader(context, "id_tenant");
        var idClient = GetRequiredIntHeader(context, "id_client");

        try
        {
            while (await datas.MoveNext(context.CancellationToken))
            {
                var item = datas.Current;
                logger.LogTrace($"Send item(SendData):{item.Id}");

                var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span)
                    ?? throw new InvalidOperationException($"Unable to deserialize RPC entity type '{item.EntityType}'.");
                await UpdateItemAsync(data, context.CancellationToken);

                foreach (var channel in Connections)
                {
                    if (channel.Key != idClient)
                        await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
                }
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            return new SyncDataResult
            {
                Success = false
            };
        }

        return new SyncDataResult
        {
            Success = true
        };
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

    private async Task UpdateItemAsync(IRpcDataModel entity, CancellationToken cancellationToken)
    {
        try
        {
            var entityType = dbContext.Model.FindEntityType(entity.GetType())
                ?? throw new InvalidOperationException($"The entity {entity.GetType().FullName} is not mapped.");
            var primaryKey = entityType.FindPrimaryKey()
                ?? throw new InvalidOperationException($"The entity {entity.GetType().FullName} doesn't have a primary key.");
            var keyValues = primaryKey.Properties
                .Select(property => property.PropertyInfo?.GetValue(entity)
                    ?? property.FieldInfo?.GetValue(entity)
                    ?? throw new InvalidOperationException($"The key property {property.Name} cannot be read."))
                .ToArray();

            var existing = await dbContext.FindAsync(entityType.ClrType, keyValues, cancellationToken);
            if (existing is null)
            {
                dbContext.Add(entity);
            }
            else
            {
                dbContext.Entry(existing).CurrentValues.SetValues(entity);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "An error occurred while updating the entity.");
        }
    }
}
