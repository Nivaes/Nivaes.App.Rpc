# Nivaes.App.Rpc.AspNetCore.EntityFrameworkCore

Adaptador de servidor que conecta los endpoints RPC de `Nivaes.App.Rpc.AspNetCore` con un `DbContext` de Entity Framework Core. Permite usar las entidades sincronizables del modelo EF Core como almacén de datos.

## Configuración

Registra el contexto con su proveedor de base de datos y después asócialo a un repositorio RPC:

```csharp
builder.AddDbContext<AppDbContext>(options =>
	options.UseNpgsql(connectionString));

builder.RpcService()
	.AddEfcRpcService<AppDbContext>(repositoryName: "Orders");

var app = builder.Build();
app.InitializeRpcServer();
```

El `AppDbContext` debe estar registrado en el contenedor de dependencias y mapear los tipos que implementan `IRpcDataModel`. El nombre del repositorio debe coincidir con el configurado por los clientes.

Al enviar datos, el proveedor busca la entidad por su clave: inserta entidades nuevas o copia los valores a las existentes. Al solicitar datos, consulta las entidades sincronizables del contexto y devuelve los cambios ordenados por `DateTimeStampTicks`. El proveedor excluye los tipos base abstractos para no enviar dos veces las mismas entidades.

## Columnas de sincronización

El paquete `Nivaes.App.Rpc.EntityFrameworkCore` aporta `RpcProperties()` para configurar en cada entidad los campos `DateTimeStampTicks` y `DeleteDateTimeStampTicks` y sus índices. Úsalo en el mapeo de cada tipo RPC:

```csharp
modelBuilder.Entity<Order>(entity =>
{
	entity.HasKey(x => x.Id);
	entity.RpcProperties();
});
```

Este adaptador no crea ni migra el esquema de la base de datos; administra el proveedor RPC sobre el contexto que configura la aplicación.
