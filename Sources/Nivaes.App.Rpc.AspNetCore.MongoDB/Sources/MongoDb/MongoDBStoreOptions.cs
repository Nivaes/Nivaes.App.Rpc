namespace Nivaes.App.Rpc.AspNetCore.MongoDB;

public sealed class MongoDBStoreOptions
{
    private readonly Dictionary<Type, string> collectionNames = [];

    public MongoDBStoreOptions CollectionName<T>(string collectionName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(collectionName);
        collectionNames[typeof(T)] = collectionName;
        return this;
    }

    internal string GetCollectionName(Type documentType)
    {
        return collectionNames.TryGetValue(documentType, out var collectionName)
            ? collectionName
            : documentType.Name;
    }
}