using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Nivaes.App.Rpc.Client.Hosting
{
    public static class RpcHostExtension
    {
        internal static IServiceProvider? ServiceProvider;

        public static IHostApplicationBuilder AddRpcClient(this IHostApplicationBuilder builder,
            Action<IServiceProvider, RpcClientOptionsBuilder> configureAction)
        {
            ArgumentNullException.ThrowIfNull(configureAction);

            builder.Services.AddSingleton<RpcClientOptions>(sp =>
            {
                var optionsBuilder = new RpcClientOptionsBuilder();
                configureAction.Invoke(sp, optionsBuilder);
                return optionsBuilder.Build();
            });

            builder.Services.AddSingleton<GrpcChannel>(sp =>
            {
                var options = sp.GetRequiredService<RpcClientOptions>();
                return GrpcChannel.ForAddress(options.Url, new GrpcChannelOptions
                {
                    HttpHandler = new SocketsHttpHandler
                    {
                        KeepAlivePingDelay = TimeSpan.FromSeconds(30),
                        KeepAlivePingTimeout = TimeSpan.FromSeconds(10),
                        EnableMultipleHttp2Connections = true
                    }
                });
            });

            builder.Services.AddSingleton<ISyncDataService>(sp =>
            {
                var channel = sp.GetRequiredService<GrpcChannel>();

                return new RpcSyncDataServiceClient(channel);
            });

            builder.Services.AddSingleton<RpcSyncDataSignal>();

            builder.Services.AddSingleton<SyncClientConfiguration>(sp =>
            {
                var options = sp.GetRequiredService<RpcClientOptions>();
                return new SyncClientConfiguration
                {
                    IdClient = options.IdClient,
                    IdTenant = options.IdTenant,
                    IdRepository = options.IdRepository
                };
            });

            return builder;
        }

        public static async Task<IServiceProvider> InitializeRpcClientAsync(this IServiceProvider serviceProvider)
        {
            return serviceProvider;
        }
    }
}
