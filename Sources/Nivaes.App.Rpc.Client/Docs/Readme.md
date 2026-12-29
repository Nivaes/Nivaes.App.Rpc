# Nivaes.App.Rpc.Client

Infraestructura común para los clientes RPC. Proporciona el canal gRPC, el contrato `ISyncDataService`, la cola local de mensajes pendientes y el servicio en segundo plano que solicita cambios iniciales, mantiene la recepción en tiempo real y envía cambios al servidor.

## Cola local y trabajador

`RpcSyncCacheLiteDatabase<TContext>` almacena temporalmente los mensajes `SyncData` y la marca temporal de la última lectura. Si no se ha confirmado el envío, los mensajes permanecen en la cola para un intento posterior. El trabajador recibe la configuración del cliente (`IdRepository`, `IdTenant` e `IdClient`) y se ocupa de la comunicación gRPC.

Este paquete contiene la infraestructura, no la integración con el almacenamiento de entidades de la aplicación. Instala una integración de cliente como `Nivaes.App.Rpc.Client.EntityFrameworkCore` o `Nivaes.App.Rpc.Client.LiteDB`; esos paquetes registran el contexto, detectan cambios y guardan los datos recibidos.

## Identificadores

- `IdRepository` selecciona el proveedor de persistencia registrado en el servidor.
- `IdTenant` identifica el ámbito de datos compartido por los clientes del mismo tenant.
- `IdClient` identifica de forma única cada cliente conectado y evita reenviarle sus propios cambios.

Al configurar el cliente, usa los mismos valores de repositorio y tenant que el servidor y un `IdClient` distinto para cada instancia.
