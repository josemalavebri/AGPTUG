# Contratos y seguridad

## Revisar un contrato

1. Localiza la acción HTTP y sus atributos en `Controllers/Api`. La vista MVC se localiza en `Controllers/View`. Por ejemplo, `AreaConocimientoController` sirve la vista y `AreasConocimientoController` sirve los datos.
2. Contrasta verbo, URL, identificadores de ruta y parámetros de consulta con [apiRoutes.js](../../src/AGPTUG.Web/wwwroot/js/constants/apiRoutes.js) y el servicio JavaScript.
3. Compara DTO y consumidor. Revisa nombres JSON, campos opcionales, nulabilidad, paginación y estados HTTP. Una respuesta 204 carece de cuerpo.
4. Comprueba las respuestas de éxito y error. El filtro de validación y el middleware centralizan el contrato de error. Para la validación HTTP 400, `error.validationErrors` agrupa los mensajes por campo JSON. Véanse los helpers y reglas en [Backend](backend.md).

En Usuarios y Propuestas Históricas, la respuesta entrega `PagedResult<T>` dentro de `data`; la página consume tanto `items` como los metadatos de paginación. Comprueba los valores iniciales que aplica el servidor cuando se omiten parámetros. Si los filtros necesitan catálogos de opciones, revisa los permisos de esos endpoints junto con los del listado.

Los listados de gestión envían siempre `orden` como parámetro de consulta: `Desc` para «Más reciente» (valor inicial) o `Asc` para «Más antiguo». El servidor aplica `Desc` si se omite y rechaza valores ajenos al enum con HTTP 400 y `error.validationErrors.orden`. El orden se aplica en Data antes de materializar y, si hay paginación, antes de seleccionar la página. El ID desempata las fechas iguales o determina el orden cuando no hay fecha fiable. El control «Limpiar» restaura `Desc` junto con los demás criterios. El significado concreto de «Más reciente» está en [Ordenamiento de listados](../modulos/ordenamiento-listados.md).

Las reglas de negocio que detectan valores repetidos en campos de una solicitud usan el mismo `error.validationErrors`, para que el cliente presente cada error junto al campo correspondiente.
Cuando ambos tipos de validación se ejecutan para una solicitud, la respuesta 400 reúne todos los campos detectados en un solo `error.validationErrors`.
En objetos anidados, las claves usan la ruta JSON completa en camelCase, por ejemplo `perfilDocente.tituloTercerNivel`.

## Edición y baja lógica

Los DTO de estudiantes, usuarios y perfil de usuario exponen `correoInstitucional` para el correo institucional de la persona. Las solicitudes de creación y actualización y las respuestas usan el mismo nombre JSON.

Todos los formularios y DTO de actualización omiten el campo `activo`. Las operaciones de edición se aplican a registros activos y conservan su estado. La baja lógica se realiza exclusivamente mediante `DELETE`.

## Autenticación y autorización HTTP

La cookie de sesión identifica al usuario. En [Program.cs](../../src/AGPTUG.Web/Program.cs), `UseAuthentication()` se ejecuta antes de `UseAuthorization()`. Los nombres de política se definen en [AppPolicies.cs](../../src/AGPTUG.Shared/Constants/AppPolicies.cs) y los roles de cada política se registran en [WebDependencyInjection.cs](../../src/AGPTUG.Web/WebDependencyInjection.cs).

- Declara el permiso HTTP con `[Authorize(Policy = AppPolicies.…)]`. La política del controlador y la de la acción, cuando existen ambas, **deben cumplirse las dos**. Usa la primera para el acceso común y añade una segunda solo cuando la acción requiera mayor restricción. No dupliques la decisión de roles en un filtro MVC.
- Distingue el permiso para ejecutar la acción del acceso al registro concreto. Conserva las comprobaciones de alcance en el servidor. El menú y los botones reflejan los permisos; ocultarlos no sustituye la autorización del endpoint.
- Usa `RolInstitucional` cuando la operación está reservada a los roles institucionales registrados y `UsuarioAutenticado` cuando basta una sesión válida. No deduzcas los roles solo del nombre de una política: `SoloAdministrador` también incluye a Dev.

### Sesión ausente o acceso denegado

| Resultado de autorización | API bajo `/api` | Vistas MVC |
| --- | --- | --- |
| No hay una sesión válida | `401 Unauthorized`, sin redirección | Redirige a `/Auth` |
| Hay sesión, pero la política no se cumple | `403 Forbidden`, sin redirección | Redirige a `/Auth/AccessDenied` |

Los eventos de autenticación por cookie aplican esta diferencia en [WebDependencyInjection.cs](../../src/AGPTUG.Web/WebDependencyInjection.cs). [ApiAuthorizationMiddlewareResultHandler.cs](../../src/AGPTUG.Web/Infrastructure/Authorization/ApiAuthorizationMiddlewareResultHandler.cs) contiene una implementación alternativa que escribiría errores JSON, pero **no está registrada**; no asumas que los rechazos de política llevan un cuerpo JSON.

### Verificación de acceso

Prueba el acceso directo con una petición anónima, una identidad permitida y una identidad autenticada sin permiso. Comprueba también que una petición rechazada no llegue a la escritura y que el alcance sobre el recurso se conserve. Revisa el hub cuando cambie similitud. Los ejemplos de autorización por cookie están en [AuthorizationTests.cs](../../tests/AGPTUG.Tests.Integration/Api/AuthorizationTests.cs) y las instrucciones para ejecutarlos en [Pruebas](../operacion/pruebas.md).
