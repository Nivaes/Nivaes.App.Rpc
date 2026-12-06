using Nivaes.App.Rpc.Protocol;

namespace Nivaes.App.Rpc;

public interface ISyncDataService
{
    IAsyncEnumerable<SyncData> Connect(SyncConnectionRequestMessage request, CancellationToken cancellationToken = default);

    IAsyncEnumerable<SyncData> GetData(SyncDataRequestMessage request, CancellationToken cancellationToken = default);

    Task<SyncDataResultMessage> SendData(IAsyncEnumerable<SyncData> datas, uint idRepository, uint idTenant, uint idClient, CancellationToken cancellationToken = default);
}
