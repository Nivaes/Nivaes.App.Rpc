using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Nivaes.App.Rpc.Sample.Server;

namespace Nivaes.App.Rpc.Sample.Client;

public class ServerDatabaseContextFactory
    : IDesignTimeDbContextFactory<ServerDatabaseContext>
{
    public ServerDatabaseContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DbAppSample")
            ?? throw new InvalidOperationException("Connection string 'DbAppSample' is not configured.");

        var optionsBuilder = new DbContextOptionsBuilder<ServerDatabaseContext>();

        optionsBuilder.UseNpgsql(
           connectionString,
               b => b.MigrationsAssembly(typeof(ServerDatabaseContextFactory).Assembly.FullName));

        return new ServerDatabaseContext(optionsBuilder.Options);
    }
}
