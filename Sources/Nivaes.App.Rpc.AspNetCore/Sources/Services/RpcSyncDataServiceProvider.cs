using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.AspNetCore;

internal abstract class RpcSyncDataServiceProvider(ILogger logger)
    : IRpcSyncDataServiceProvider
{
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    #region Connect
    async Task IRpcSyncDataServiceProvider.Connect(
        SyncConnectionRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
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
    #endregion

    Task IRpcSyncDataServiceProvider.GetData(SyncDataRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        logger.LogTrace($"RpcGetData: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");

        return GetData(request.IdTenant, request.IdClient, request.LastTimestampTicks, responseStream, logger, context.CancellationToken);
    }

    public abstract Task GetData(uint idTenant, uint idClient, long lastTimestampTicks, IServerStreamWriter<SyncData> responseStream, ILogger logger, CancellationToken cancellationToken);

    protected async Task WriteData(IRpcDataModel syncData, IServerStreamWriter<SyncData> responseStream)
    {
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

    async Task<SyncDataResult> IRpcSyncDataServiceProvider.SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    {
        logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");

        var headers = context.RequestHeaders;
        var idTenant = uint.Parse(headers.FirstOrDefault(x => x.Key == "id_tenant")!.Value!);
        var idClient = uint.Parse(headers.FirstOrDefault(x => x.Key == "id_client")!.Value!);

        try
        {
            while (await datas.MoveNext(context.CancellationToken))
            {
                var item = datas.Current;
                logger.LogTrace($"Send item(SendData):{item.Id}");

                var data = (IRpcDataModel?)SerializerModel.Deserialize(item.EntityType, item.Data.Span)
                    ?? throw new InvalidOperationException($"Unable to deserialize RPC entity type '{item.EntityType}'.");

                await Task.WhenAll(
                    Task.Run(async () =>
                    {
                        await SendData(idTenant, idClient, data, logger, context.CancellationToken);
                    }),
                    Task.Run(async () =>
                    {
                        foreach (var channel in Connections)
                        {
                            if (channel.Key != idClient)
                                await channel.Value.Writer.WriteAsync(item, context.CancellationToken);
                        }
                    })
                );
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

    public abstract Task SendData(uint idTenant, uint idClient, IRpcDataModel data, ILogger logger, CancellationToken cancellationToken);

}
