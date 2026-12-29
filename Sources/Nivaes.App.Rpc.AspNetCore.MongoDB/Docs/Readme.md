# Nivaes.App.Rpc.AspNetCore.MongoDB

Integración de persistencia MongoDB para los servicios RPC de Nivaes.App.Rpc en ASP.NET Core. El paquete registra un proveedor de sincronización por repositorio y almacena cada tipo de modelo en una colección con el nombre CLR del tipo, dentro de la base de datos del tenant.

## Requisitos

- ASP.NET Core y el paquete `Nivaes.App.Rpc.AspNetCore`.
- MongoDB registrado en el host, por ejemplo, mediante .NET Aspire.
- Modelos sincronizables registrados en la aplicación cliente y en el servidor.

## Configuración

Registra el servicio RPC y vincúlalo al nombre de la conexión MongoDB configurada por el host:

```csharp
using Nivaes.App.Rpc.AspNetCore;
using Nivaes.App.Rpc.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.RpcService()
	.AddMongoRpcService(
		repositoryName: "DbAppMongo",
		mongoConnectionName: "DbAppMongo",
		configureStoreOptions: options =>
		{
			options.CollectionName<Pedido>("pedidos");
		});

var app = builder.Build();
app.InitializeRpcServer();

// Registra aquí los modelos RPC de la aplicación.
await app.RunAsync();
```

`repositoryName` identifica el repositorio que utilizarán los clientes al enviar y solicitar datos. `mongoConnectionName` debe coincidir con el nombre de conexión MongoDB del host.

## Identificadores Guid

MongoDB requiere una representación BSON definida para los valores `Guid`. Al llamar a `AddMongoRpcService`, este paquete configura la representación `GuidRepresentation.Standard` para los `Guid` serializados, incluidos los que aparecen dentro de los modelos guardados como `DataItem`. También define esa representación explícitamente para el identificador `MongoDocument.Id`.

Por tanto, usa `AddMongoRpcService` durante la configuración del host, antes de realizar operaciones que serialicen modelos en MongoDB. Esto evita errores como:

```text
GuidSerializer cannot serialize a Guid when GuidRepresentation is Unspecified
```

## Persistencia

Los datos se guardan en la base `Db-{idTenant}` y en una colección determinada por el tipo runtime del modelo. De forma predeterminada, el nombre de colección es `data.GetType().Name`; puedes asignar nombres explícitos mediante `MongoDBStoreOptions.CollectionName<T>()`:

```csharp
.AddMongoRpcService(
	repositoryName: "Orders",
	mongoConnectionName: "DbAppMongo",
	configureStoreOptions: options =>
	{
		options.CollectionName<Pedido>("pedidos");
		options.CollectionName<Usuario>("usuarios");
	});
```

Cada documento contiene el identificador, el modelo RPC y la marca de tiempo recibida. Al solicitar datos, el proveedor busca documentos RPC en las colecciones de esa base. Los modelos deben estar registrados con el mecanismo de serialización RPC de la aplicación para poder deserializarse durante la sincronización.
