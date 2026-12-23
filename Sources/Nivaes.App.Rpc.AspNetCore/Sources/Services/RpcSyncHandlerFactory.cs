using System.Diagnostics;
using Grpc.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Nivaes.App.Rpc.AspNetCore;

internal sealed class RpcSyncHandlerFactory(IServiceProvider services)
{
    [DebuggerHidden]
    public IRpcSyncDataServiceProvider Create(uint idRepository)
    {
        return services.GetKeyedService<IRpcSyncDataServiceProvider>(idRepository)
            ?? throw new RpcException(new Status(
                StatusCode.NotFound,
                $"No sync data provider is registered for repository '{idRepository}'."));
    }
}