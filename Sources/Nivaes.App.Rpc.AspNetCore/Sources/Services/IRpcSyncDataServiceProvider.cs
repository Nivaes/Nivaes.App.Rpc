using Grpc.Core;

namespace Nivaes.App.Rpc.AspNetCore;

public interface IRpcSyncDataServiceProvider
{
    Task Connect(SyncConnectionRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context);

    Task GetData(SyncDataRequest request, IServerStreamWriter<SyncData> responseStream, ServerCallContext context);

    Task<SyncDataResult> SendData(IAsyncStreamReader<SyncData> datas, ServerCallContext context);
}
