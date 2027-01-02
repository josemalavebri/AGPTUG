# Contratos y seguridad

## Respuestas y listados

En Usuarios y Propuestas Históricas, la respuesta entrega `PagedResult<T>` dentro de `data`; la página consume tanto `items` como los metadatos de paginación.

Los listados de gestión envían siempre `orden` como parámetro de consulta: `Desc` para «Más reciente» (valor inicial) o `Asc` para «Más antiguo». El servidor aplica `Desc` si se omite y rechaza valores ajenos al enum con HTTP 400 y `error.validationErrors.orden`. El significado concreto de «Más reciente» está en [Ordenamiento de listados](ordenamiento-listados.md).

### Errores de validación

El HTTP 400 por validación conserva `error.code` y `error.message`. `error.validationErrors` contiene listas de mensajes por campo JSON. Los errores de formato JSON también usan este contrato.

Las reglas de negocio que detectan valores repetidos en campos de una solicitud usan el mismo `error.validationErrors`, para que el cliente presente cada error junto al campo correspondiente.
Cuando ambos tipos de validación se ejecutan para una solicitud, la respuesta 400 reúne todos los campos detectados en un solo `error.validationErrors`.
En objetos anidados, las claves usan la ruta JSON completa en camelCase, por ejemplo `perfilDocente.tituloTercerNivel`.

## Edición y baja lógica

Los DTO de estudiantes, usuarios y perfil de usuario exponen `correoInstitucional` para el correo institucional de la persona. Las solicitudes de creación y actualización y las respuestas usan el mismo nombre JSON.

Todos los formularios y DTO de actualización omiten el campo `activo`. Las operaciones de edición se aplican a registros activos y conservan su estado. La baja lógica se realiza exclusivamente mediante `DELETE`.

## Autenticación y autorización HTTP

La cookie de sesión identifica al usuario. En [Program.cs](../../src/AGPTUG.Web/Program.cs), `UseAuthentication()` se ejecuta antes de `UseAuthorization()`. Los nombres de política se definen en [AppPolicies.cs](../../src/AGPTUG.Shared/Constants/AppPolicies.cs) y los roles de cada política se registran en [WebDependencyInjection.cs](../../src/AGPTUG.Web/WebDependencyInjection.cs).

- Si el controlador y la acción declaran políticas con `[Authorize]`, **ambas deben cumplirse**.
- El permiso de la acción no concede por sí solo acceso a un registro. El servidor también comprueba el alcance donde corresponde. Ocultar un elemento de la interfaz no protege el endpoint.
- `RolInstitucional` exige un rol institucional registrado; `UsuarioAutenticado` exige una sesión válida. `SoloAdministrador` incluye a Administrador y Dev.

### Sesión ausente o acceso denegado

| Resultado de autorización | API bajo `/api` | Vistas MVC |
| --- | --- | --- |
| No hay una sesión válida | `401 Unauthorized`, sin redirección | Redirige a `/Auth` |
| Hay sesión, pero la política no se cumple | `403 Forbidden`, sin redirección | Redirige a `/Auth/AccessDenied` |

Los eventos de autenticación por cookie aplican esta diferencia en [WebDependencyInjection.cs](../../src/AGPTUG.Web/WebDependencyInjection.cs). [ApiAuthorizationMiddlewareResultHandler.cs](../../src/AGPTUG.Web/Infrastructure/Authorization/ApiAuthorizationMiddlewareResultHandler.cs) contiene una implementación alternativa que escribiría errores JSON, pero **no está registrada**; no asumas que los rechazos de política llevan un cuerpo JSON.
