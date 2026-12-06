using Microsoft.Extensions.Logging;
using Grpc.Core;
using Nivaes.App.Rpc.Protocol;

namespace Nivaes.App.Rpc.AspNetCore.Hosting;

public class RpcEchoService(ILogger<RpcEchoService> logger) 
    : global::Nivaes.App.Rpc.Protocol.RpcEchoService.RpcEchoServiceBase
{
    public override Task<EchoReply> Echo(EchoRequest request, ServerCallContext context)
    {
        if (context.CancellationToken.IsCancellationRequested)
            return Task.FromResult(new EchoReply());

        logger.LogInformation("Echo{Message}", request.Message);
        return Task.FromResult(new EchoReply { Message = request.Message });
    }
}
