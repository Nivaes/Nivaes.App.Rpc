using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.AspNetCore;

internal sealed class RpcSyncDataService(
    RpcSyncHandlerFactory handlerFactory,
    ILogger<RpcSyncDataService> logger)
    : global::Nivaes.App.Rpc.SyncDataService.SyncDataServiceBase
{
    public override Task Connect(
        SyncConnectionRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc connect");

        return handlerFactory.Create(request.IdRepository).Connect(request, responseStream, context);
    }

    public override Task GetData(
        SyncDataRequest request,
        IServerStreamWriter<SyncData> responseStream,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc GetData");

        return handlerFactory.Create(request.IdRepository).GetData(request, responseStream, context);
    }

    public override Task<SyncDataResult> SendData(
        IAsyncStreamReader<SyncData> datas,
        ServerCallContext context)
    {
        logger.LogDebug("Rpc SendData");

        var idRepository = GetIdRepository(context);
        return handlerFactory.Create(idRepository).SendData(datas, context);
    }

    private static uint GetIdRepository(ServerCallContext context)
    {
        var value = context.RequestHeaders.FirstOrDefault(header => header.Key == "idrepository")?.Value;
        if (uint.TryParse(value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var idRepository))
        {
            return idRepository;
        }

        throw new RpcException(new Status(StatusCode.InvalidArgument, "The idrepository header is required and must be an unsigned integer."));
    }
}