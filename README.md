# Nivaes.App.Rpc

Biblioteca para sincronizar modelos de datos entre aplicaciones cliente y un servidor mediante gRPC. Los clientes detectan cambios en sus modelos, los guardan temporalmente en una cola local y los envían al servidor. El servidor persiste los datos mediante el proveedor configurado para cada repositorio y retransmite los cambios a los demás clientes conectados.

## Componentes

| Paquete | Función |
| --- | --- |
| [`Nivaes.App.Rpc`](Sources/Nivaes.App.Rpc.Shared/Docs/Readme.md) | Contratos compartidos, interfaz `IRpcDataModel` y mensajes de sincronización. |
| [`Nivaes.App.Rpc.Client`](Sources/Nivaes.App.Rpc.Client/Docs/Readme.md) | Canal gRPC, cola LiteDB de cambios pendientes y trabajador común de sincronización. |
| [`Nivaes.App.Rpc.Client.EntityFrameworkCore`](Sources/Nivaes.App.Rpc.Client.EntityFrameworkCore/Docs/Readme.md) | Intercepta `SaveChanges` de EF Core y aplica los cambios recibidos a un `DbContext`. |
| [`Nivaes.App.Rpc.Client.LiteDB`](Sources/Nivaes.App.Rpc.Client.LiteDB/Docs/Readme.md) | Sincroniza modelos almacenados en LiteDB. |
| [`Nivaes.App.Rpc.AspNetCore.Server`](Sources/Nivaes.App.Rpc.AspNetCore/Docs/Readme.md) | Endpoints gRPC y enrutamiento de sincronización en ASP.NET Core. |
| [`Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore`](Sources/Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore/Docs/Readme.md) | Proveedor de persistencia de servidor basado en EF Core. |
| [`Nivaes.App.Rpc.AspNetCore.MongoDB`](Sources/Nivaes.App.Rpc.AspNetCore.MongoDB/Docs/Readme.md) | Proveedor de persistencia de servidor basado en MongoDB. |
| [`Nivaes.App.Rpc.AspNetCore.Marten`](Sources/Nivaes.App.Rpc.AspNetCore.Marten/Docs/Readme.md) | Proveedor de persistencia de servidor basado en Marten/PostgreSQL. |
| [`Nivaes.App.Rpc.EntityFrameworkCore`](Sources/Nivaes.App.Rpc.EntityFrameworkCore/Docs/Readme.md) | Extensiones de mapeo y actualización para las entidades RPC de EF Core. |
| [`Nivaes.App.Rpc.SourceGenerator`](Sources/Nivaes.App.Rpc.SourceGenerator/Docs/Readme.md) | Proyecto de analizador/generador Roslyn; la implementación del generador está actualmente deshabilitada. |

Los clientes y servidores deben compartir tipos de modelo serializables. Escoge una integración de cliente y una o varias integraciones de servidor según tus necesidades; cada repositorio RPC debe tener un proveedor registrado.

## Requisitos

- SDK de .NET 11. El repositorio fija la versión `11.0.101` en `global.json`.
- En el servidor, la base de datos correspondiente al proveedor que se vaya a utilizar (EF Core, MongoDB o PostgreSQL/Marten).
- En el cliente, una integración de almacenamiento compatible: EF Core o LiteDB.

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

El proyecto que contiene los modelos debe referenciar `Nivaes.App.Rpc`. Registra explícitamente cada modelo con el serializador en todos los procesos que lo usen:

```csharp
SerializerModel.Register<Customer>();
```

No dependas de generación automática de código para el registro de modelos: el generador de este repositorio está deshabilitado actualmente.

## Configuración del servidor

Instala `Nivaes.App.Rpc.AspNetCore.Server` y el paquete de persistencia que vayas a usar. Por ejemplo, con EF Core registra el contexto y asígnalo al repositorio RPC:

```csharp
using Nivaes.App.Rpc.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.AspNetCore;
using Nivaes.Serializer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("OrdersDatabase")));

builder.RpcService()
	.AddEfcRpcService<AppDbContext>(repositoryName: "Orders");

var app = builder.Build();

SerializerModel.Register<Customer>();

app.InitializeRpcServer();
await app.RunAsync();
```

`AppDbContext` debe estar registrado en el contenedor de dependencias y mapear las entidades sincronizables. También puedes registrar `AddMongoRpcService` o `AddMartenRpcService` desde sus paquetes respectivos; cada proveedor se configura para un `repositoryName` y su correspondiente integración de base de datos.

Puedes encadenar varias llamadas a `AddEfcRpcService<TDbContext>` para registrar contextos distintos. Cada llamada debe usar un `repositoryName` único, y cada `TDbContext` debe estar registrado en el contenedor de dependencias.

Las llamadas de sincronización se enrutan al proveedor registrado para su repositorio. Utiliza el mismo nombre de repositorio en cliente y servidor.

## Configuración del cliente

Instala `Nivaes.App.Rpc.Client` y la integración de almacenamiento que corresponda. Este ejemplo utiliza EF Core; la llamada configura la URL del servidor, el repositorio, el tenant, el cliente y el proveedor de base de datos:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.Client.Hosting;
using Nivaes.Serializer;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRpcClient<AppDbContext>(
	options => options
		.UseUrl(new Uri("https://localhost:7121"))
		.UseRepository("Orders")
		.UseTenant(100)
		.UseClient(1)
		.UseCache("syncache.db"),
	(_, dbOptions) => dbOptions.UseSqlite("Data Source=client.db"));

SerializerModel.Register<Customer>();

using var host = builder.Build();
await host.RunAsync();
```

`AppDbContext` debe mapear las entidades sincronizables. El cliente guarda temporalmente los mensajes pendientes en una base LiteDB local `syncache-{NombreDelContexto}.db`. Usa el mismo repositorio y tenant que el servidor, y un `idClient` distinto para cada instancia. Con la integración LiteDB, configura un contexto `LiteDBContext` y una base LiteDB para los propios modelos.

## Ejecutar el ejemplo

El repositorio incluye un servidor, clientes de consola, modelos compartidos y un AppHost de .NET Aspire que configura PostgreSQL, MongoDB y las referencias entre servicios:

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

