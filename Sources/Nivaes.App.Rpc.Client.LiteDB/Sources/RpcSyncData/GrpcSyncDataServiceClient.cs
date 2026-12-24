//using System.Globalization;
//using System.Runtime.CompilerServices;
//using Google.Protobuf;
//using Grpc.Core;
//using Grpc.Net.Client;
//using Nivaes.App.Rpc.Protocol;

//namespace Nivaes.App.Rpc.Client.RpcSyncData;

//public sealed class GrpcSyncDataServiceClient(GrpcChannel channel) : ISyncDataService
//{
//    private readonly SyncDataService.SyncDataServiceClient client = new(channel);

//    public IAsyncEnumerable<SyncData> Connect(SyncConnectionRequestMessage request, CancellationToken cancellationToken = default)
//    {
//        var call = client.Connect(request, cancellationToken: cancellationToken);

//        return ReadResponse(call, cancellationToken);
//    }

//    public IAsyncEnumerable<SyncData> GetData(SyncDataRequestMessage request, CancellationToken cancellationToken = default)
//    {
//        var call = client.GetData(request, cancellationToken: cancellationToken);

//        return ReadResponse(call, cancellationToken);
//    }

//    public async Task<SyncDataResultMessage> SendData(
//        IAsyncEnumerable<SyncData> datas,
//        uint idRepository,
//        uint idTenant,
//        uint idClient,
//        CancellationToken cancellationToken = default)
//    {
//        var headers = new Metadata
//        {
//            { "id_tenant", idTenant.ToString(CultureInfo.InvariantCulture) },
//            { "id_client", idClient.ToString(CultureInfo.InvariantCulture) }
//        };

//        using var call = client.SendData(headers, cancellationToken: cancellationToken);

//        await foreach (var data in datas.WithCancellation(cancellationToken))
//        {
//            await call.RequestStream.WriteAsync(ToMessage(data));
//        }

//        await call.RequestStream.CompleteAsync();

//        return await call.ResponseAsync;
//    }

//    private static async IAsyncEnumerable<SyncData> ReadResponse(
//        AsyncServerStreamingCall<SyncDataMessage> call,
//        [EnumeratorCancellation] CancellationToken cancellationToken)
//    {
//        using (call)
//        {
//            while (await call.ResponseStream.MoveNext(cancellationToken))
//            {
//                yield return FromMessage(call.ResponseStream.Current);
//            }
//        }
//    }

//    private static SyncDataMessage ToMessage(SyncData data) => new()
//    {
//        Id = data.Id.ToString("D"),
//        EntityType = data.EntityType,
//        Data = ByteString.CopyFrom(data.Data),
//        TimeStampTicks = data.TimeStampTicks
//    };

//    private static SyncData FromMessage(SyncDataMessage data) => new()
//    {
//        Id = Guid.Parse(data.Id),
//        EntityType = data.EntityType,
//        Data = data.Data.ToByteArray(),
//        TimeStampTicks = data.TimeStampTicks
//    };
//}