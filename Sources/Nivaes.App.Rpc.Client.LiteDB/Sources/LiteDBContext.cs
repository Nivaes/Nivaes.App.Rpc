using LiteDB;

namespace Nivaes.App.Rpc.Client.LiteDB;

public class LiteDBContext : IDisposable
{
    private LiteDatabase? database;

    public LiteDatabase Database => database
        ?? throw new InvalidOperationException("LiteDB has not been configured. Call UseLiteDB first.");

    public void UseLiteDB(string connectionString, BsonMapper? mapper = null)
    {
        if (database is not null)
            throw new InvalidOperationException("LiteDB has already been configured.");

        database = new LiteDatabase(connectionString, mapper);
    }

    public ILiteCollection<T> GetCollection<T>(string? name = null)
        => Database.GetCollection<T>(name);

    public void Dispose()
    {
        database?.Dispose();
        database = null;
    }
}
