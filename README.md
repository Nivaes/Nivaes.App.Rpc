# Nivaes.App.Rpc

Biblioteca para sincronizar modelos de datos entre aplicaciones cliente y un servidor mediante gRPC. En el cliente, un interceptor de Entity Framework Core detecta los cambios de las entidades y los guarda en una cola local; un servicio en segundo plano los envía al servidor, que persiste los datos en MongoDB y los distribuye a los demás clientes conectados.

## Componentes

| Paquete/proyecto | Función |
| --- | --- |
| `Nivaes.App.Rpc` | Contratos compartidos, modelos de sincronización y registro de tipos. |
| `Nivaes.App.Rpc.Client` | Integración con EF Core, almacenamiento local de cambios y cliente gRPC. |
| `Nivaes.App.Rpc.AspNetCore.Server` | Servicios gRPC para ASP.NET Core y persistencia de sincronización en MongoDB. |
| `Nivaes.App.Rpc.SourceGenerator` | Genera el método de registro de los modelos que implementan `IRpcDataModel`. |

Los proyectos de cliente y servidor deben compartir los mismos tipos de modelo serializables para que ambos extremos puedan interpretar los datos sincronizados.

## Requisitos

- SDK de .NET 11. El repositorio fija la versión `11.0.100` en `global.json`.
- MongoDB disponible para el servidor, registrado con Aspire bajo el nombre de conexión indicado al configurar RPC.
- En el cliente, un `DbContext` de EF Core y un proveedor de base de datos configurado por la aplicación.

## Modelos sincronizables

Las entidades que se quieran sincronizar deben implementar `IRpcDataModel`, definir un identificador `Guid` y proporcionar marcas de tiempo de modificación y eliminación:

```csharp
using Nivaes.App.Rpc;

public sealed class Customer : IRpcDataModel
{
	public Guid Id { get; set; }
	public long DateTimeStampTicks { get; set; }
	public long? DeleteDateTimeStampTicks { get; set; }

	public string? Name { get; set; }
}
```

El proyecto que contiene los modelos debe referenciar `Nivaes.App.Rpc`. El generador detecta las clases concretas que implementan `IRpcDataModel` y proporciona `GeneratedRegisterRpcDataModelsExtensions.RegisterRpcDataModelsActions()`. Invoca ese método al iniciar tanto el cliente como el servidor, en los ensamblados que contienen los modelos.

## Configuración del servidor

El paquete `Nivaes.App.Rpc.AspNetCore.Server` proporciona las extensiones para registrar y mapear los servicios. El nombre de conexión debe corresponder al cliente MongoDB configurado en el host Aspire:

```csharp
using Nivaes.App.Rpc.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.RpcService()
	.AddMongoRpcService(idRepository: 1, mongoConnectionName: "DbAppMongo")
	.AddEfcRpcService<AppDbContext>(idRepository: 2);
var app = builder.Build();

Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions
	.RegisterRpcDataModelsActions();

app.InitializeRpcServer();
await app.RunAsync();
```

En este ejemplo, la llamada generada pertenece al *namespace* `Nivaes.App.Rpc.Sample`, que es el *namespace* raíz del proyecto compartido de modelos. En tu aplicación, usa el *namespace* raíz y el ensamblado donde se definieron tus modelos. El servidor expone los servicios de sincronización y guarda los documentos en MongoDB.

Puedes encadenar varias llamadas a `AddEfcRpcService<TDbContext>` para registrar contextos distintos. Cada llamada debe usar un `IdRepository` único, y cada `TDbContext` debe estar registrado en el contenedor de dependencias.

Las llamadas de sincronización se enrutan al proveedor registrado para su `IdRepository`. Incluye ese identificador en `SyncConnectionRequest` y `SyncDataRequest`; `SendData` lo transmite automáticamente como metadato gRPC desde el argumento `idRepository` del cliente.

## Configuración del cliente

El paquete `Nivaes.App.Rpc.Client` registra el contexto de la aplicación con el interceptor de sincronización y arranca un trabajador gRPC al iniciar el host. Configure la URL del servidor, los identificadores de cliente y tenant y el proveedor EF Core:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.Client.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRpcClient<AppDbContext>(
	new Uri("https://localhost:7121"),
	idTenant: 100,
	idClient: 1,
	(services, options) => options.UseSqlite("Data Source=client.db"));

Nivaes.App.Rpc.Sample.GeneratedRegisterRpcDataModelsExtensions
	.RegisterRpcDataModelsActions();

using var host = builder.Build();
await host.Services.InitializeRpcClientAsync();
await host.RunAsync();
```

`AppDbContext` representa el contexto de la aplicación y debe incluir las entidades sincronizables. La biblioteca configura además una base SQLite local (`syncache.db`) para almacenar temporalmente los datos pendientes de enviar. Use un `idClient` distinto para cada cliente y el mismo `idTenant` para los clientes que pertenezcan al mismo tenant.

## Ejecutar el ejemplo

El repositorio incluye un servidor, clientes de consola, modelos compartidos y un AppHost de .NET Aspire que configura MongoDB y las referencias entre servicios:

```shell
dotnet run --project Orchestration/Nivaes.App.Rpc.Sample.AppHost/Nivaes.App.Rpc.Sample.AppHost/Nivaes.App.Rpc.Sample.AppHost.csproj
```

Para ejecutar las pruebas desde la raíz del repositorio:

```shell
dotnet test Nivaes.App.Rpc.slnx
```

## Documentación adicional

- [Gestión de bases de datos y migraciones](Docs/Database.md)
- [Código fuente y ejemplos](https://github.com/Nivaes/Nivaes.App.Rpc)

## Licencia

Este proyecto se distribuye bajo la licencia [MIT](LICENSE.txt).

