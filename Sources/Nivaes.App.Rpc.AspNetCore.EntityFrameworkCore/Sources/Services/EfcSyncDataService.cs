using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Protocol;

namespace Nivaes.App.Rpc.AspNetCore.MongoDB;

[Obsolete]
internal sealed class EfcSyncDataService(ILogger<EfcSyncDataService> logger)
    : global::Nivaes.App.Rpc.Protocol.SyncDataService.SyncDataServiceBase
{
    private const string CollectionName = "Items";
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    #region Connect
    public override async Task Connect(
        SyncConnectionRequestMessage request,
        IServerStreamWriter<SyncDataMessage> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc connect");

        var channel = Channel.CreateUnbounded<SyncData>();

        Connections[request.IdClient] = channel;

        try
        {
            await foreach (var message in ReadMessages(channel.Reader, context.CancellationToken))
            {
                await responseStream.WriteAsync(ToMessage(message));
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

    public override async Task GetData(
        SyncDataRequestMessage request,
        IServerStreamWriter<SyncDataMessage> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc GetData");

        throw new NotImplementedException();
    }

    public override async Task<SyncDataResultMessage> SendData(
        IAsyncStreamReader<SyncDataMessage> datas,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc SendData");

        throw new NotImplementedException();
    }

    private static SyncDataMessage ToMessage(SyncData data) => new()
    {
        Id = data.Id.ToString("D"),
        EntityType = data.EntityType,
        Data = ByteString.CopyFrom(data.Data),
        TimeStampTicks = data.TimeStampTicks
    };

    private static SyncData FromMessage(SyncDataMessage data) => new()
    {
        Id = Guid.Parse(data.Id),
        EntityType = data.EntityType,
        Data = data.Data.ToByteArray(),
        TimeStampTicks = data.TimeStampTicks
    };
}


