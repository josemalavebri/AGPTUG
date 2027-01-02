# Revisar un contrato HTTP

Usa este procedimiento al cambiar rutas, DTO, respuestas o permisos. Consulta la [referencia vigente](../referencia/contratos-y-seguridad.md).

## Pasos

1. Localiza la acción HTTP y sus atributos en `Controllers/Api`. La vista MVC se localiza en `Controllers/View`. Por ejemplo, `AreaConocimientoController` sirve la vista y `AreasConocimientoController` sirve los datos.
2. Contrasta verbo, URL, identificadores de ruta y parámetros de consulta con [apiRoutes.js](../../src/AGPTUG.Web/wwwroot/js/constants/apiRoutes.js) y el servicio JavaScript.
3. Compara DTO y consumidor. Revisa nombres JSON, campos opcionales, nulabilidad, paginación y estados HTTP. Una respuesta 204 carece de cuerpo.
4. Comprueba las respuestas de éxito y error. El filtro de validación y el middleware centralizan el contrato de error. Contrasta el [contrato de errores de validación](../referencia/contratos-y-seguridad.md#errores-de-validación). Véanse los helpers y reglas en [Backend](cambiar-backend.md).
5. En listados paginados, comprueba los valores que aplica el servidor al omitir parámetros y los permisos de los catálogos usados por los filtros.

### Verificación de acceso

Declara el permiso común en el controlador y añade una política a la acción solo si necesita mayor restricción. Comprueba los roles efectivos en la [referencia de autorización](../referencia/contratos-y-seguridad.md#autenticación-y-autorización-http), no solo por el nombre de la política. Conserva el control de acceso al registro en el servidor y evita duplicar la decisión de roles en un filtro MVC.

Prueba el acceso directo con una petición anónima, una identidad permitida y una identidad autenticada sin permiso. Comprueba también que una petición rechazada no llegue a la escritura y que el alcance sobre el recurso se conserve. Revisa el hub cuando cambie similitud. Los ejemplos de autorización por cookie están en [AuthorizationTests.cs](../../tests/AGPTUG.Tests.Integration/Api/AuthorizationTests.cs) y las instrucciones para ejecutarlos en [Pruebas](verificar-cambios.md).
