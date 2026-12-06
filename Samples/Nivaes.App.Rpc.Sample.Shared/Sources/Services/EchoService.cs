using Microsoft.Extensions.Logging;
using Grpc.Core;
using Nivaes.App.Rpc.Protocol;

namespace Nivaes.App.Rpc.Sample.Hosting;

public class EchoService(ILogger<EchoService> logger) 
    : global::Nivaes.App.Rpc.Protocol.EchoService.EchoServiceBase
{
    public override Task<EchoReply> Echo(EchoRequest request, ServerCallContext context)
    {
        if (context.CancellationToken.IsCancellationRequested)
            return Task.FromResult(new EchoReply());

        logger.LogInformation("Echo{Message}", request.Message);
        return Task.FromResult(new EchoReply { Message = request.Message });
    }
}
