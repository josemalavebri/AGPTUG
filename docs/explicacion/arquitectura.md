# Arquitectura

La solución [AGPTUG.slnx](../../AGPTUG.slnx) reúne ocho proyectos de producción y dos proyectos de pruebas .NET. `AGPTUG.Web` es el punto de arranque y hospeda las vistas MVC, la API y SignalR.

| Proyecto | Responsabilidad |
| --- | --- |
| Web | Controladores de vista y API, Razor, JavaScript, validación HTTP y autorización. |
| Models | DTO de entrada, salida y consulta compartidos por las capas. |
| Business | Servicios, validadores y reglas de negocio. Consulta Data y usa adaptadores de Infrastructure cuando corresponde. |
| Data | Repositorios, entidades, configuraciones y migraciones del contexto principal SQL Server. |
| Shared | Tipos y constantes transversales, incluidos roles, políticas y códigos de error. |
| Infrastructure | Adaptadores de Word, Excel y cliente HTTP de similitud. |
| Data.PropuestasHistoricas | Contexto, repositorio, migraciones e importador del catálogo histórico. |
| PropuestasHistoricas.Console | Entrada de consola para importar propuestas históricas. |

El sitio y la API comparten proceso: MVC entrega el documento y JavaScript consulta la API para actualizar la interfaz. La frontera con Python es distinta: Web coordina la búsqueda y comunica el progreso mediante SignalR; FastAPI ejecuta la comparación. El contexto histórico está separado del contexto académico principal y tiene sus propias migraciones.

## Dependencias en ejecución

```mermaid
flowchart LR
    Navegador -->|MVC y API| Web["AGPTUG.Web"]
    Navegador <-->|SignalR: similitud| Web
    Web -->|Flujos académicos| Principal[("SQL Server: contexto principal")]
    Web -->|Catálogo histórico y similitud| Historicas[("SQL Server: contexto histórico")]
    Web -->|Comparación semántica| Python["FastAPI"]
    Importador["Consola de importación"] --> Historicas
```

El recorrido académico básico no necesita FastAPI ni el catálogo histórico. Web sí valida la URL de Similitud al arrancar. El contexto histórico requiere su propio esquema para los flujos que lo consultan.

## Recorrido entre capas

En una operación como listar Áreas de Conocimiento, el controlador MVC sirve Razor y `data-page` selecciona el módulo JavaScript. La página llama al servicio JavaScript, que usa `apiClient` y la ruta de API. La acción HTTP delega al servicio Business, que consulta a Data y devuelve DTO. En una escritura, la validación HTTP precede a las reglas de negocio y a la persistencia.

[Program.cs](../../src/AGPTUG.Web/Program.cs) es el punto de entrada para revisar registros de dependencias, middleware y rutas. El [mapa de módulos](../referencia/modulos.md) ayuda a localizar los archivos. Consulta [Integraciones](../como-hacer/trabajar-con-integraciones.md) para los procesos externos y el contexto histórico.
