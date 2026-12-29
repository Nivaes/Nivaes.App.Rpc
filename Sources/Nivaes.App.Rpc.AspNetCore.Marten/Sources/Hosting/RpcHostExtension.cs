using JasperFx.MultiTenancy;
using Marten;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddPostgreDocumentRpcService(
            this IRpcHostApplicationBuilder builder,
            string repositoryName,
            string connectionStringName,
            Action<MartenStoreOptions>? configureStoreOptions = null)
        {
            ArgumentException.ThrowIfNullOrEmpty(connectionStringName);

            builder.Services.AddMarten(options =>
            {
                var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
                    ?? throw new ArgumentException($"Connection string '{connectionStringName}' was not found in the application configuration.");

                // Establish the connection string to your Marten database
                options.Connection(connectionString);

                // If you want the Marten controlled PostgreSQL objects
                // in a different schema other than "public"
                options.DatabaseSchemaName = "other";

                configureStoreOptions?.Invoke(new MartenStoreOptions(options));
            }).UseLightweightSessions(); 

            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, MartenSyncDataServiceProvider>(idRepository);

            return builder;
        }
    }
}
