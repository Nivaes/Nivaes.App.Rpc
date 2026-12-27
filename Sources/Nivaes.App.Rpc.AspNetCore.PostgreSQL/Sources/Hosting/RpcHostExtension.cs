using Marten;
using Microsoft.Extensions.DependencyInjection;

namespace Nivaes.App.Rpc.AspNetCore.Hosting
{
    public static class EntityFrameworkCoreRpcServiceHostExtensions
    {
        public static IRpcHostApplicationBuilder AddPostgreDocumentRpcService(this IRpcHostApplicationBuilder builder, string repositoryName, string connectionStringName)
        {
            builder.Services.AddMarten(options =>
            {
                // Establish the connection string to your Marten database
                options.Connection(connectionStringName);

                // If you want the Marten controlled PostgreSQL objects
                // in a different schema other than "public"
                options.DatabaseSchemaName = "other";

                // There are of course, plenty of other options...
            }).UseLightweightSessions(); 

            var idRepository = repositoryName.RepositoryHash();
            builder.Services.AddKeyedScoped<IRpcSyncDataServiceProvider, PostgreDocumentSyncDataServiceProvider>(idRepository);

            return builder;
        }
    }
}
