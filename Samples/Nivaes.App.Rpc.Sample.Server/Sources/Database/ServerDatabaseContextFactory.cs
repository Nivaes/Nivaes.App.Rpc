using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Nivaes.App.Rpc.Sample.Server;

namespace Nivaes.App.Rpc.Sample.Client;

public class ServerDatabaseContextFactory
    : IDesignTimeDbContextFactory<ServerDatabaseContext>
{
    public ServerDatabaseContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ServerDatabaseContext>();

        optionsBuilder.UseNpgsql(
           "Host=localhost;Port=5432;Database=api;Username=postgres;Password=postgres",
               b => b.MigrationsAssembly(typeof(ServerDatabaseContextFactory).Assembly.FullName));

        return new ServerDatabaseContext(optionsBuilder.Options);
    }
}
