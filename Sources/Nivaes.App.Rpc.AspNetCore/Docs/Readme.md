# Nivaes.App.Rpc.AspNetCore

Infraestructura RPC para hospedar servicios gRPC en ASP.NET Core. Este paquete define los endpoints de sincronización, los contratos de proveedor del servidor y el registro por repositorio; no selecciona un motor de persistencia.

## Qué proporciona

- `RpcService()` registra gRPC y prepara el builder usado por las extensiones de persistencia.
- `InitializeRpcServer()` mapea los endpoints gRPC de sincronización y eco en la aplicación.
- `IRpcSyncDataServiceProvider` es el contrato que implementan los adaptadores de EF Core, MongoDB y PostgreSQL.
- El servicio de sincronización recibe cambios de clientes, los entrega al proveedor del repositorio correspondiente y transmite cambios a los clientes conectados.

## Configuración

Instala `Nivaes.App.Rpc.AspNetCore` y el paquete del proveedor de persistencia elegido. Registra el proveedor antes de construir la aplicación y mapea los endpoints después:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.RpcService()
	.AddEfcRpcService<AppDbContext>(repositoryName: "Orders");

var app = builder.Build();
app.InitializeRpcServer();
await app.RunAsync();
```

`AddEfcRpcService` procede del paquete `Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore`; para MongoDB o PostgreSQL usa sus paquetes y métodos de registro. Cada `repositoryName` determina a qué proveedor se enrutan las solicitudes y debe coincidir con el identificador configurado en el cliente.

El paquete base no registra un proveedor ni persiste datos por sí solo. Añade una integración de almacenamiento y registra los modelos RPC en el serializador compartido tanto en servidor como en cliente.
