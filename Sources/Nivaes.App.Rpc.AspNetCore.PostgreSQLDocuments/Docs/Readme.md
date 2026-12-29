# Nivaes.App.Rpc.AspNetCore.PostgreSQLDocuments

Register the PostgreSQL document RPC service and customize its schema and document aliases:

```csharp
builder.RpcService()
	.AddPostgreDocumentRpcService(
		repositoryName: "Documents",
		connectionStringName: "DocumentsDatabase",
		configureStoreOptions: options =>
		{
			options.DatabaseSchemaName = "Documents";
		});
```

The `configureStoreOptions` callback is optional. It receives Marten's `StoreOptions` after the connection string and default schema have been configured, so callback values can override those defaults.
