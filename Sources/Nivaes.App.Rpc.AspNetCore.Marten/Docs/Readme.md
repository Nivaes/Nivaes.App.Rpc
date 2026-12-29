# Nivaes.App.Rpc.AspNetCore.Marten

Adaptador de servidor que usa Marten y PostgreSQL para persistir modelos RPC y conectarlos con los servicios gRPC de `Nivaes.App.Rpc.AspNetCore`.

## Requisitos

- ASP.NET Core y `Nivaes.App.Rpc.AspNetCore`.
- PostgreSQL accesible desde el servidor.
- Una cadena de conexión disponible en la configuración del host.
- Modelos RPC que implementen `IRpcDataModel` y estén registrados en el serializador de la aplicación.

Instala el paquete `Nivaes.App.Rpc.AspNetCore.Marten` en el proyecto servidor.

## Cadena de conexión

`connectionStringName` es el nombre de una entrada de `ConnectionStrings`, no la cadena de conexión en sí. Por ejemplo, una configuración local puede declarar:

```json
{
  "ConnectionStrings": {
	"DocumentsDatabase": "Host=localhost;Port=5432;Database=app;Username=postgres;Password=..."
  }
}
```

En .NET Aspire, referencia el recurso PostgreSQL desde el servicio servidor; Aspire proporciona la cadena de conexión con el nombre del recurso de base de datos:

```csharp
var database = postgres.AddDatabase("DocumentsDatabase");

builder.AddProject<Projects.Server>("server")
	.WithReference(database)
	.WaitFor(database);
```

## Registro del servicio

Registra el proveedor durante la configuración del host, antes de construir la aplicación:

```csharp
using Nivaes.App.Rpc.AspNetCore;
using Nivaes.App.Rpc.AspNetCore.Hosting;
using Nivaes.Serializer;

var builder = WebApplication.CreateBuilder(args);

builder.RpcService()
	.AddMartenRpcService(
		repositoryName: "Orders",
		connectionStringName: "DocumentsDatabase",
		configureStoreOptions: options =>
		{
			options.DatabaseSchemaName = "documents";
			options.Schema.For<Pedido>().DocumentAlias("pedidos");
		});

var app = builder.Build();
app.InitializeRpcServer();

SerializerModel.Register<Pedido>();

await app.RunAsync();
```

`Pedido` debe implementar `IRpcDataModel`. Registra con `SerializerModel` todos los tipos enviados o recibidos por RPC, tanto en el servidor como en los clientes que los utilicen.

`repositoryName` identifica el repositorio RPC y debe coincidir con el nombre usado por los clientes. `connectionStringName` selecciona `ConnectionStrings:{connectionStringName}` de la configuración. Si la entrada no existe, la configuración falla con una excepción descriptiva.

## Opciones del almacén

El callback `configureStoreOptions` es opcional y recibe directamente `Marten.StoreOptions` — no se necesita una clase wrapper. El esquema predeterminado de esta integración es `other`; puedes cambiarlo y configurar los alias de los documentos directamente:

```csharp
configureStoreOptions: options =>
{
	options.DatabaseSchemaName = "documents";
	options.Schema.For<Pedido>().DocumentAlias("pedidos");
}
```

El callback se ejecuta después de establecer la conexión y el esquema predeterminado; los valores que configures pueden reemplazar esos valores. También tienes acceso a las demás opciones de Marten a través del mismo objeto.

## Sincronización y multi-tenancy

Los documentos recibidos se guardan en PostgreSQL. El identificador del tenant RPC determina el tenant usado para almacenar y consultar los datos. Al solicitar datos, el proveedor busca los tipos de documento registrados que implementan `IRpcDataModel`, filtra por `DateTimeStampTicks` y los envía en orden ascendente.

`DatabaseSchemaName` configura el esquema SQL común del almacén; no crea un esquema PostgreSQL distinto por tenant.
