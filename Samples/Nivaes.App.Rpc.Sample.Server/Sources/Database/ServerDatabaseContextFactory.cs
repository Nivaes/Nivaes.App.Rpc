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
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DbAppSample");

        var optionsBuilder = new DbContextOptionsBuilder<ServerDatabaseContext>();

        optionsBuilder.UseNpgsql(
           connectionString,
               b => b.MigrationsAssembly(typeof(ServerDatabaseContextFactory).Assembly.FullName));

        return new ServerDatabaseContext(optionsBuilder.Options);
    }
}
