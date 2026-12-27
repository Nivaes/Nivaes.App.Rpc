using System.Linq.Expressions;
using LiteDB;

namespace Nivaes.App.Rpc.Client.LiteDB;

public sealed class LiteDBCollection<T>(
    ILiteCollection<T> collection,
    Action<IRpcDataModel>? recordChanged)
{
    public BsonValue Insert(T item)
    {
        var restoreTimestamp = SetTimestamp(item);
        BsonValue id;
        try
        {
            id = collection.Insert(item);
        }
        catch
        {
            restoreTimestamp?.Invoke();
            throw;
        }

        NotifyChanged(item);
        return id;
    }

    public void Insert(BsonValue id, T item)
    {
        var restoreTimestamp = SetTimestamp(item);
        try
        {
            collection.Insert(id, item);
        }
        catch
        {
            restoreTimestamp?.Invoke();
            throw;
        }

        NotifyChanged(item);
    }

    public int Insert(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var count = 0;
        foreach (var item in items)
        {
            Insert(item);
            count++;
        }

        return count;
    }

    public int InsertBulk(IEnumerable<T> items) => Insert(items);

    public bool Update(T item)
    {
        var restoreTimestamp = SetTimestamp(item);
        bool updated;
        try
        {
            updated = collection.Update(item);
        }
        catch
        {
            restoreTimestamp?.Invoke();
            throw;
        }

        if (updated)
            NotifyChanged(item);
        else
            restoreTimestamp?.Invoke();

        return updated;
    }

    public bool Update(BsonValue id, T item)
    {
        var restoreTimestamp = SetTimestamp(item);
        bool updated;
        try
        {
            updated = collection.Update(id, item);
        }
        catch
        {
            restoreTimestamp?.Invoke();
            throw;
        }

        if (updated)
            NotifyChanged(item);
        else
            restoreTimestamp?.Invoke();

        return updated;
    }

    public int Update(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var count = 0;
        foreach (var item in items)
        {
            if (Update(item))
                count++;
        }

        return count;
    }

    public bool Upsert(T item)
    {
        var restoreTimestamp = SetTimestamp(item);
        bool upserted;
        try
        {
            upserted = collection.Upsert(item);
        }
        catch
        {
            restoreTimestamp?.Invoke();
            throw;
        }

        if (upserted)
            NotifyChanged(item);
        else
            restoreTimestamp?.Invoke();

        return upserted;
    }

    public int Upsert(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var count = 0;
        foreach (var item in items)
        {
            if (Upsert(item))
                count++;
        }

        return count;
    }

    public T? FindById(BsonValue id) => collection.FindById(id);

    public IEnumerable<T> FindAll() => collection.FindAll();

    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate, int skip = 0, int limit = int.MaxValue)
        => collection.Find(predicate, skip, limit);

    public T? FindOne(Expression<Func<T, bool>> predicate) => collection.FindOne(predicate);

    public int Count() => collection.Count();

    public bool Delete(BsonValue id) => collection.Delete(id);

    private static Action? SetTimestamp(T item)
    {
        if (item is not IRpcDataModel dataModel)
            return null;

        var previousTimestamp = dataModel.DateTimeStampTicks;
        dataModel.DateTimeStampTicks = DateTime.UtcNow.Ticks;
        return () => dataModel.DateTimeStampTicks = previousTimestamp;
    }

    private void NotifyChanged(T item)
    {
        if (item is IRpcDataModel dataModel)
            recordChanged?.Invoke(dataModel);
    }
}
