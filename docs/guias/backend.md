# Backend de AGPTUG

Rutas relativas a `src/`. Usa como referencia el flujo de `AreasConocimiento` en `GestionInvestigacion`. Para cambios existentes conserva las particularidades del módulo.

## De la petición a la base de datos

1. **Contrato.** En `AGPTUG.Models/<Dominio>/<Modulo>/Request` y `Response` define los DTO necesarios. Sigue los sufijos `CreateRequestDto`, `UpdateRequestDto` y `ResponseDto`. Distingue lista y detalle cuando difieran, como en Perfil Docente. Expón únicamente los campos que el cliente puede consultar o modificar.
2. **HTTP.** En `AGPTUG.Web/Controllers/Api/<Dominio>` deriva de `BaseApiController`. La base aporta `api/[controller]` y `ValidationModelFilter`. Revisa autorización, políticas y alcance del usuario. Delega las reglas al servicio y usa las restricciones de ruta existentes, por ejemplo `{id:int}`.
3. **Negocio.** En `AGPTUG.Business/Services/<Dominio>` separa `Interfaces/I…Service` e `Implementations/…Service`. Inyecta dependencias por constructor. Coordina comprobaciones, permisos y escritura. Coloca reglas reutilizables en `Validations/<Dominio>` siguiendo el patrón `…BusinessValidator`.
4. **Datos.** En `AGPTUG.Data/Repositories/<Dominio>` sigue la misma separación entre interfaz e implementación. Encapsula consultas y escrituras en el repositorio. Usa métodos asíncronos con sufijo `Async` y espera cada operación de EF Core.
5. **Registro.** Revisa `BusinessDependencyInjection.cs` y `DataDependencyInjection.cs`. Registra servicios, validadores y repositorios con el ciclo de vida del módulo, normalmente `AddScoped`. Comprueba los registros de Web e Infrastructure si cambia una integración. El arranque está en `AGPTUG.Web/Program.cs`.

En C# sigue los espacios de nombres de archivo, cuatro espacios de indentación, tipos y métodos PascalCase, parámetros camelCase y campos privados `_camelCase` del código vecino. Declara las directivas `using` compartidas en el archivo de `global using` del proyecto, como `BusinessGlobalUsing.cs` en Business.

## Respuestas y errores

| Resultado | Helper de la API |
| --- | --- |
| Consulta con datos | `Success(data)` |
| Resultado `PagedResult<T>` como dato de respuesta | `Success(data)` |
| Alta | `SuccessCreate(data)` o `SuccessCreate()` según contrato |
| Operación sin cuerpo | `SuccessNoContent()` |

Para errores de negocio sigue `BusinessException` y los códigos de `AGPTUG.Shared`. Por ejemplo, un área ausente usa `ErrorCode.NotFound` y un nombre duplicado usa `ErrorCode.Conflict`. Conserva la traducción central de excepciones en `ExceptionMiddleware`. Comprueba el registro efectivo de validadores en `WebDependencyInjection.cs` antes de depender de validación automática.

Si una regla de negocio valida campos de una solicitud, incluye sus nombres JSON y mensajes en `BusinessException.ValidationErrors` con `ErrorCode.Validation`. El middleware devuelve el mismo contrato 400 por campo que usa la validación de entrada HTTP.

Cuando una escritura necesita devolver juntos errores de formato y de negocio, el validador HTTP puede consultar un servicio de validación de Business y agregar sus resultados por campo. El servicio de escritura vuelve a comprobar las reglas antes de persistir para proteger otros consumidores y cambios concurrentes.

Las solicitudes de la API se validan mediante `ValidationModelFilter`, que resuelve los validadores FluentValidation registrados por `WebDependencyInjection`. Define las reglas de entrada en `AGPTUG.Web/Infrastructure/Validations` y mantén los DTO de `AGPTUG.Models` libres de DataAnnotations. Las comprobaciones de obligatoriedad, longitud, formato, identificadores positivos y colecciones de la solicitud pertenecen exclusivamente a FluentValidation; no las repitas en Business. Business conserva las reglas de dominio: existencia, unicidad, permisos, estados y relaciones. Las reglas de entrada deben respetar las restricciones de las configuraciones de Data. Una respuesta 400 por validación conserva `error.code` y `error.message` y añade `error.validationErrors`, un objeto cuyas claves son los campos JSON y cuyos valores son listas de mensajes. Los errores de formato JSON también usan este contrato.

Para comprobaciones directas en servicios, `BusinessValidationExtensions` ofrece `RequireFound(mensaje)` para resultados obligatorios cuya ausencia produce `NotFound` y `RequireCondition(codigo, mensaje)` para condiciones que deben cumplirse. Las reglas de dominio encapsuladas se invocan mediante el validador del módulo.

## EF Core y SQL Server

- Define entidades en `AGPTUG.Data/Persistence/Entities/<Dominio>` y mapeos en `Configurations/<Dominio>` con `IEntityTypeConfiguration<T>`. Revisa el `DbSet` de `Persistence/Context/AGPTUGDbContext.cs`. El contexto descubre configuraciones por ensamblado y aplica filtros globales.
- En lecturas usa `AsNoTracking()`, filtros y proyección con `Select` antes de materializar. Ordena de forma estable antes de paginar. Reutiliza `ExecuteAsync` y `SaveChangesAsync` del servicio de persistencia donde el repositorio los emplea.
- En entidades con `Activo` booleano, comprueba el filtro global y las reglas de baja lógica. Limita `IgnoreQueryFilters()` a consultas que realmente deban incluir registros ocultos. Verifica relaciones e índices únicos antes de desactivar o reutilizar nombres.
- Si cambia el esquema, revisa la migración y el snapshot del contexto correcto junto con índices, claves, datos iniciales y reversión. Mantén separadas la generación de la migración y su aplicación a una base de datos.

### Consultas de listados

El parámetro transversal es `orden`, de tipo `EOrderDirection`, con `Desc` como valor inicial. Los endpoints que solo reciben el criterio usan `OrderQueryDto`; los que tienen filtros propios lo incluyen en su DTO de consulta. `ValidationModelFilter` ejecuta el validador registrado para rechazar valores ajenos al enum. El controlador pasa la consulta a Business y Data sin ordenar los DTO ya materializados.

En listados **no paginados**, el repositorio aplica los filtros que admite y ordena el `IQueryable` antes de proyectar y materializar. `OrderByDirection` invierte el campo elegido y añade el ID como desempate cuando el campo es una fecha; si el ID es el criterio principal, se ordena una sola vez por él. Los filtros que solo existen en la interfaz permanecen en el frontend.

En listados **paginados**, aplica búsqueda y filtros antes de contar. Ordena de forma estable antes de `Skip` y `Take`, y proyecta solo la página. Devuelve `PagedResult<T>` con `Items`, `Page`, `PageSize`, `TotalRecords` y `TotalPages`; `HasPreviousPage` y `HasNextPage` se derivan de esos valores. Usuarios pasa `UsuarioQueryDto` entre capas; Propuestas Históricas conserva sus parámetros separados de página, tamaño y búsqueda y usa `OrderQueryDto` en Web para validar `orden`. Comprueba que los filtros sobre relaciones respeten su estado activo y los filtros globales de EF Core.

## Integraciones y pruebas

`AGPTUG.Infrastructure` contiene adaptadores de Excel, Word y similitud. `AGPTUG.Herramientas` contiene la consola y el contexto de propuestas históricas, además de `AGPTUG.Similitud` en Python. Distingue `PropuestasHistoricasDbContext` del contexto principal. Si cambia un contrato, revisa ambos extremos, incluidos el cliente y el hub SignalR `/hubs/propuestas` cuando corresponda.

Prueba la regla modificada con xUnit desde la raíz. `tests/AGPTUG.Tests` contiene pruebas unitarias para validaciones y lógica aislada; `tests/AGPTUG.Tests.Integration` contiene pruebas de persistencia y API. Para un catálogo cubre éxito, registro ausente, duplicado y baja con referencias según corresponda. Verifica con SQL Server de prueba las reglas que dependen de filtros, índices o traducción de consultas. En la API comprueba el estado HTTP, el cuerpo y los permisos. Para similitud ejecuta por separado el flujo Python afectado con una entrada conocida. Las convenciones y comandos están en [Pruebas](../operacion/pruebas.md).
