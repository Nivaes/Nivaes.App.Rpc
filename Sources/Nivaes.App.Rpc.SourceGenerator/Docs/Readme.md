# Nivaes.App.Rpc.SourceGenerator

Proyecto de analizador/generador Roslyn asociado a Nivaes.App.Rpc. Su objetivo es generar código de apoyo a partir de los modelos RPC durante la compilación y distribuirse como analizador de C# (no como una biblioteca de ejecución).

## Estado actual

La implementación del generador de registro se encuentra actualmente deshabilitada en el código fuente. Por tanto, instalar este paquete no genera hoy una extensión de registro de modelos. Registra los tipos requeridos mediante el serializador de la aplicación y comprueba la generación efectiva en la salida del compilador antes de depender de código generado.

## Uso previsto

Cuando se habilite una implementación del generador, el paquete se agregará al proyecto que contiene los modelos RPC como analizador de compilación. El generador podrá examinar los tipos que implementan `IRpcDataModel` y producir los helpers de registro, evitando mantener manualmente listas de tipos en cliente y servidor.

Este paquete no implementa el transporte gRPC ni persiste datos; esas responsabilidades pertenecen a los paquetes compartidos, de cliente y de servidor.
