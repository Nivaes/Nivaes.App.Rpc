# Nivaes.App.Rpc.AspNetCore.PostgreSQLDocuments

Integración de Marten y PostgreSQL para sincronizar modelos RPC en un servidor ASP.NET Core. El paquete registra el almacén Marten y el proveedor RPC asociado al repositorio.

## Requisitos

- ASP.NET Core y `Nivaes.App.Rpc.AspNetCore`.
- PostgreSQL accesible desde el servidor.
- Una cadena de conexión disponible en la configuración del host.
- Modelos RPC que implementen `IRpcDataModel` y estén registrados en el serializador de la aplicación.

Instala el paquete `Nivaes.App.Rpc.AspNetCore.PostgreSQLDocuments` en el proyecto servidor.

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
using Marten;
using Nivaes.App.Rpc.AspNetCore;
using Nivaes.App.Rpc.AspNetCore.Hosting;
using Nivaes.Serializer;

var builder = WebApplication.CreateBuilder(args);

builder.RpcService()
	.AddPostgreDocumentRpcService(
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

## Opciones de Marten

El callback `configureStoreOptions` es opcional. Recibe `PostgreDocumentStoreOptions`, un envoltorio propio que expone:

- `DatabaseSchemaName`: esquema de PostgreSQL donde Marten crea sus objetos. Su valor predeterminado en esta integración es `other`.
- `Schema`: acceso al registro de esquemas de Marten. Úsalo para configurar alias y otras reglas de documentos, por ejemplo `options.Schema.For<Pedido>().DocumentAlias("pedidos")`.
- `MartenOptions`: acceso al `StoreOptions` completo de Marten para configuraciones avanzadas.

El callback se ejecuta después de establecer la cadena de conexión y los valores predeterminados. Por tanto, los valores que configures pueden reemplazarlos. El alias de un documento (`DocumentAlias`) y el esquema de PostgreSQL (`DatabaseSchemaName`) son ajustes diferentes: el primero cambia el nombre lógico de la tabla del documento y el segundo determina el esquema SQL.

Para configurar otros ajustes de Marten, accede a `options.MartenOptions` desde el callback. Esto permite usar las opciones de Marten sin ampliar `PostgreDocumentStoreOptions`; consulta la documentación de Marten para conocer el efecto de cada ajuste, especialmente las opciones de creación y actualización automática del esquema en producción.

## Sincronización y multi-tenancy

Los documentos recibidos se guardan con Marten y el identificador del tenant RPC se utiliza como identificador del tenant de Marten. Al solicitar datos, el proveedor busca los tipos de documento registrados que implementan `IRpcDataModel`, filtra por `DateTimeStampTicks` y los envía en orden ascendente.

`DatabaseSchemaName` configura el esquema SQL común del almacén; no crea un esquema PostgreSQL distinto por tenant. La separación de tenants la gestiona Marten mediante la sesión creada para el `idTenant` recibido.
