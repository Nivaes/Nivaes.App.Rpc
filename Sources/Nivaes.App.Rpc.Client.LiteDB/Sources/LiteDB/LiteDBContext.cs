using LiteDB;

namespace Nivaes.App.Rpc.Client.LiteDB;

public class LiteDBContext : IDisposable
{
    private LiteDatabase? database;

    internal LiteDatabase Database => database
        ?? throw new InvalidOperationException("LiteDB has not been configured. Call UseLiteDB first.");

    public event Action<IRpcDataModel>? RecordChanged;

    public void UseLiteDB(string connectionString, BsonMapper? mapper = null)
    {
        if (database is not null)
            throw new InvalidOperationException("LiteDB has already been configured.");

        database = new LiteDatabase(connectionString, mapper);
    }

    public LiteDBCollection<T> GetCollection<T>(string? name = null)
        => new(Database.GetCollection<T>(name), RecordChanged);

    public void Dispose()
    {
        database?.Dispose();
        database = null;
    }
}


