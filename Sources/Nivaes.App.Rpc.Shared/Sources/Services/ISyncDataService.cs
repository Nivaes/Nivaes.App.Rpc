using Nivaes.App.Rpc.Protocol;

namespace Nivaes.App.Rpc;

public interface ISyncDataService
{
    IAsyncEnumerable<SyncData> Connect(SyncConnectionRequest request, CancellationToken cancellationToken = default);

    IAsyncEnumerable<SyncData> GetData(SyncDataRequest request, CancellationToken cancellationToken = default);

    Task<SyncDataResult> SendData(IAsyncEnumerable<SyncData> datas, uint idRepository, uint idTenant, uint idClient, CancellationToken cancellationToken = default);
}
