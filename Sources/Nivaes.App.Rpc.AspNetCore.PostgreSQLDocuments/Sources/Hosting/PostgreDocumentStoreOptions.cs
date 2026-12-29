using Marten;

namespace Nivaes.App.Rpc.AspNetCore.Hosting;

public sealed class PostgreDocumentStoreOptions
{
    internal PostgreDocumentStoreOptions(StoreOptions storeOptions)
    {
        MartenOptions = storeOptions;
    }

    public StoreOptions MartenOptions { get; }

    public MartenRegistry Schema => MartenOptions.Schema;

    public string DatabaseSchemaName
    {
        get => MartenOptions.DatabaseSchemaName;
        set => MartenOptions.DatabaseSchemaName = value;
    }
}