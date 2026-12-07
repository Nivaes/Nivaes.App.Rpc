using Grpc.Core;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore;

internal class EfcSyncDataServiceProvider(ILogger<EfcSyncDataServiceProvider> logger)
    : IRpcSyncDataServiceProvider
{
    public Task Connect(SyncConnectionRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        throw new NotImplementedException();
    }

    public Task GetData(SyncDataRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context)
    {
        throw new NotImplementedException();
    }

    public Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
}
