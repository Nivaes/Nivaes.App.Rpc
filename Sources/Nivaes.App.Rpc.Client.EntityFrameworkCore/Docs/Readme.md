# Nivaes.App.Rpc.Client.EntityFrameworkCore

Integración de cliente para sincronizar entidades de un `DbContext` de Entity Framework Core. Un interceptor de `SaveChanges` serializa las entidades RPC modificadas y las deja en la cola local; un servicio en segundo plano las transmite por gRPC y aplica en el contexto los datos recibidos.

## Registro

```csharp
using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.Client.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRpcClient<AppDbContext>(
	options => options
		.UseUrl(new Uri("https://localhost:7121"))
		.UseRepository("Orders")
		.UseTenant(10)
		.UseClient(1)
		.UseCache("syncache.db"),
	(_, dbOptions) => dbOptions.UseSqlite("Data Source=client.db"));

using var host = builder.Build();
await host.RunAsync();
```

El `DbContext` debe mapear las entidades que implementan `IRpcDataModel`. `repositoryName` debe coincidir con el repositorio del servidor; cada cliente necesita un `idClient` único y comparte `idTenant` con los clientes del mismo ámbito.

## Comportamiento

- Intercepta inserciones, modificaciones y eliminaciones de EF Core antes de guardar y añade los modelos RPC a una base LiteDB local de cola (`syncache-{NombreDelContexto}.db`).
- Registra un `IDbContextFactory<TContext>` agrupado y añade el interceptor a las opciones de EF Core.
- Al iniciar, solicita los datos posteriores a la última marca temporal guardada; después mantiene una conexión de recepción y envía los cambios locales cuando se señaliza la cola.
- Al aplicar datos recibidos, suspende el interceptor para evitar que una actualización procedente del servidor vuelva a encolarse como cambio local.

Configura en el contexto las columnas y los índices de sincronización con `RpcProperties()` del paquete `Nivaes.App.Rpc.EntityFrameworkCore`. Registra también los tipos RPC en el serializador compartido en cliente y servidor.
