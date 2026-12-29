# Nivaes.App.Rpc.EntityFrameworkCore

Extensiones de modelado y persistencia de Entity Framework Core para las entidades RPC.

## `RpcProperties()`

Usa esta extensión en el mapeo de cada entidad que implementa `IRpcDataModel`:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
	modelBuilder.Entity<Order>(entity =>
	{
		entity.HasKey(x => x.Id);
		entity.RpcProperties();
	});
}
```

La extensión mapea `DateTimeStampTicks` como columna obligatoria e indexada, y `DeleteDateTimeStampTicks` como columna nullable e indexada. Estos valores permiten consultar los registros modificados recientemente y representar eliminaciones lógicas durante la sincronización.

El paquete también incluye la lógica para insertar o actualizar una entidad recibida, resolviendo primero entidades relacionadas que ya existen en el contexto. No registra un proveedor de base de datos ni configura el `DbContext`; combínalo con el proveedor EF Core elegido por la aplicación y, en el servidor, con `Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore`.
