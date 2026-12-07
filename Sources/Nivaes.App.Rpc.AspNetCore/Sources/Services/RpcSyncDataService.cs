using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Google.Protobuf;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Nivaes.App.Rpc.Protocol;

namespace Nivaes.App.Rpc.AspNetCore.Hosting;

internal sealed class RpcSyncDataService(ILogger<RpcSyncDataService> logger)
    : global::Nivaes.App.Rpc.SyncDataService.SyncDataServiceBase
{
    private const string CollectionName = "Items";
    private static readonly ConcurrentDictionary<uint, Channel<SyncData>> Connections = new();

    #region Connect
    public override async Task Connect(
        SyncConnectionRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc connect");

        throw new NotImplementedException();
    }
    #endregion

    public override async Task GetData(
        SyncDataRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc GetData");

        throw new NotImplementedException();
    }

    public override async Task<SyncDataResult> SendData(
        IAsyncStreamReader<SyncData> datas,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc SendData");

        throw new NotImplementedException();
    }
}