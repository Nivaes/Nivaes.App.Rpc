using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Nivaes.App.Rpc.Sample.Client;

public class ClientDatabaseContextFactory
    : IDesignTimeDbContextFactory<ClientDatabaseContext>
{
    public ClientDatabaseContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ClientDatabaseContext>();

        options.UseSqlite("Data Source=client.db");

        return new ClientDatabaseContext(options.Options);
    }
}
