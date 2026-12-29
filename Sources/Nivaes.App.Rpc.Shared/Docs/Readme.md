# Nivaes.App.Rpc.Shared

Contratos y tipos compartidos por clientes y servidores de Nivaes.App.Rpc. Este paquete define el modelo RPC sincronizable, las solicitudes y resultados de sincronización, el servicio gRPC abstracto y los helpers para identificar repositorios.

## Modelo sincronizable

Implementa `IRpcDataModel` en cada entidad que se intercambiará:

```csharp
public sealed class Order : IRpcDataModel
{
	public Guid Id { get; set; }
	public long DateTimeStampTicks { get; set; }
	public long? DeleteDateTimeStampTicks { get; set; }
}
```

`Id` identifica el registro; `DateTimeStampTicks` se usa para ordenar y solicitar cambios desde una marca temporal; `DeleteDateTimeStampTicks` permite representar la marca temporal de una eliminación lógica. Los modelos concretos y sus campos deben poder serializarse en ambos extremos.

## Servicio de sincronización

`ISyncDataService` ofrece tres flujos: `GetData` para recuperar cambios desde una marca temporal, `Connect` para recibir notificaciones de cambios en tiempo real y `SendData` para enviar un flujo al servidor. Los mensajes de protocolo incluyen el tipo del modelo, su identificador, los datos serializados y la marca temporal.

Los paquetes de cliente y servidor implementan este contrato sobre gRPC y se ocupan del almacenamiento. El paquete compartido no registra servicios ni elige un proveedor de base de datos.

## Identificador de repositorio

Las extensiones de registro aceptan normalmente el nombre legible del repositorio y lo convierten a un identificador numérico estable. Usa el mismo nombre en cliente y servidor para que las llamadas se enruten al mismo proveedor.
