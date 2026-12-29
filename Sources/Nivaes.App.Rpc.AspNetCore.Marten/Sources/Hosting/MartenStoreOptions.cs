using Marten;

namespace Nivaes.App.Rpc.AspNetCore.Hosting;

public sealed class MartenStoreOptions
{
    internal MartenStoreOptions(StoreOptions storeOptions)
    {
        MartenOptions = storeOptions;
    }

    public StoreOptions MartenOptions { get; }

    public string DatabaseSchemaName
    {
        get => MartenOptions.DatabaseSchemaName;
        set => MartenOptions.DatabaseSchemaName = value;
    }

    public void DocumentName<TDocument>(string tableName)
    {
        ArgumentException.ThrowIfNullOrEmpty(tableName);

        MartenOptions.Schema.For<TDocument>().DocumentAlias(tableName);
    }

    public void DocumentName<TDocument>(string tableName, string schemaName)
    {
        ArgumentException.ThrowIfNullOrEmpty(tableName);
        ArgumentException.ThrowIfNullOrEmpty(schemaName);

        MartenOptions.Schema.For<TDocument>().DatabaseSchemaName(schemaName).DocumentAlias(tableName);
    }
}