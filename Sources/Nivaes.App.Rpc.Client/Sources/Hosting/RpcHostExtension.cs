using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Nivaes.App.Rpc.Client.Hosting
{
    public static class RpcHostExtension
    {
        internal static IServiceProvider? ServiceProvider;

        public static IHostApplicationBuilder AddRpcClient(this IHostApplicationBuilder builder,
            Action<RpcClientOptionsBuilder> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);

            var optionsBuilder = new RpcClientOptionsBuilder();
            configure(optionsBuilder);
            return AddRpcClient(builder, optionsBuilder.Build());
        }

        public static IHostApplicationBuilder AddRpcClient(this IHostApplicationBuilder builder,
            RpcClientOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            options.Validate();

            return AddRpcClientCore(builder, options.Url, options.IdRepository, options.IdTenant, options.IdClient);
        }

        private static IHostApplicationBuilder AddRpcClientCore(this IHostApplicationBuilder builder,
            Uri url,
            uint idRepository,
            uint idTenant,
            uint idClient)
        {
            builder.Services.AddSingleton<GrpcChannel>(sp =>
            {
                return GrpcChannel.ForAddress(url, new GrpcChannelOptions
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

            builder.Services.AddSingleton<SyncClientConfiguration>(
                new SyncClientConfiguration
                {
                    IdClient = idClient,
                    IdTenant = idTenant,
                    IdRepository = idRepository
                }
            );

            return builder;
        }

        public static async Task<IServiceProvider> InitializeRpcClientAsync(this IServiceProvider serviceProvider)
        {
            return serviceProvider;
        }
    }
}
