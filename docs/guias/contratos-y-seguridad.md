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

## Revisar permisos

Declara los permisos HTTP con `[Authorize]` y las políticas registradas de ASP.NET Core. Usa una política en el controlador para el acceso común y políticas adicionales en las acciones que requieren un permiso más restrictivo. No dupliques la misma regla de roles en filtros MVC. Las comprobaciones sobre el registro concreto siguen aplicándose donde corresponda.

Inspecciona los atributos del controlador y la acción, las políticas registradas en `WebDependencyInjection.cs` y las comprobaciones de alcance en servicios. Revisa también el hub cuando cambie similitud. El menú y los botones reflejan permisos para la interfaz. La decisión de acceso se comprueba en el servidor.

Prueba el acceso directo con identidades anónima, permitida y autenticada sin permiso, según el flujo. Considera el alcance sobre el recurso y verifica que una solicitud rechazada no produzca cambios. Usa las [pruebas HTTP](../operacion/pruebas.md) como referencia para autenticación por cookies y contrato de errores.
