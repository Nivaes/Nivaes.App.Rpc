using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Nivaes.App.Rpc.Sample.Client;

public class ClientDatabaseContextFactory
    : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>();

        options.UseSqlite("Data Source=client.db");

        return new DatabaseContext(options.Options);
    }
}
