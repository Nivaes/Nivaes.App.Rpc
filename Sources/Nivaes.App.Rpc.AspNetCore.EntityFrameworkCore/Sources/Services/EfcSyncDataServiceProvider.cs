using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore;

internal class EfcSyncDataServiceProvider<TDbContext>(
    TDbContext dbContext,
    ILogger<EfcSyncDataServiceProvider<TDbContext>> logger)
    : IRpcSyncDataServiceProvider
    where TDbContext : DbContext
{
    public Task Connect(SyncConnectionRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        logger.LogTrace($"Rpc Connect: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");
        var aa = dbContext.ContextId;

        throw new NotImplementedException();
    }

    public Task GetData(SyncDataRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        logger.LogTrace($"RpcGetData: {request.IdClient} - {request.IdRepository} - {request.IdTenant} - {request.IdClient}");
        var aa = dbContext.ContextId;
        throw new NotImplementedException();
    }

    public Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    {
        logger.LogTrace($"Rpc SendData: {context.Peer} - {context.Method} - {context.Host}");
        var aa = dbContext.ContextId;

        throw new NotImplementedException();
    }
}
