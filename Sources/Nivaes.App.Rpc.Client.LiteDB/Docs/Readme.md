# Nivaes.App.Rpc.Client.LiteDB

Integración de cliente para sincronizar modelos RPC guardados en LiteDB. El paquete ofrece un contexto ligero, colecciones que detectan cambios y un trabajador gRPC que intercambia esos cambios con el servidor.

## Registro

```csharp
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.App.Rpc.Client.LiteDB;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRpcClient<ClientLiteDbContext>(
	options => options
		.UseUrl(new Uri("https://localhost:7121"))
		.UseRepository("Orders")
		.UseTenant(10)
		.UseClient(1),
	(_, context) => context.UseLiteDB("Filename=client.db"));

using var host = builder.Build();
await host.RunAsync();
```

`ClientLiteDbContext` deriva de `LiteDBContext`. Usa el mismo `repositoryName` e `idTenant` que el servidor, y asigna un `idClient` único a cada instancia.

## Contexto y colecciones

`UseLiteDB` configura la base de datos y puede recibir un `BsonMapper` personalizado. `GetCollection<T>()` devuelve un `LiteDBCollection<T>` con operaciones de inserción, actualización y upsert. Al persistir un `IRpcDataModel`, la colección actualiza su marca `DateTimeStampTicks` y notifica al sincronizador para encolar el modelo.

El trabajador guarda en LiteDB los modelos que llegan del servidor sin volver a emitir una notificación de cambio local. Los mensajes pendientes y la marca temporal de sincronización se mantienen en la base de cola local `syncache-{NombreDelContexto}.db`, separada de la base de datos de la aplicación.

Registra los tipos RPC con el serializador compartido en cliente y servidor. La base LiteDB de la aplicación debe inicializarse mediante `UseLiteDB` antes de acceder a sus colecciones.
