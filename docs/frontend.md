# Frontend de AGPTUG

Rutas relativas a `src/AGPTUG.Web`. La aplicación usa vistas MVC Razor, Bootstrap 5, Bootstrap Icons y módulos JavaScript nativos.

## Cómo añadir una página

1. Localiza la acción en `Controllers/View/<Dominio>`. Sigue `BaseViewController` y la ruta de vista del módulo. Revisa `Infrastructure/Routes/RouteConfig.cs` cuando cambie la navegación. La ruta MVC y el endpoint de datos se resuelven por separado.
2. En `Views/<Dominio>/<Modulo>/`, nombra la vista principal `<Modulo>Page.cshtml` y las vistas adicionales según su acción o contexto, con sufijo `Page.cshtml`. Define `ViewData["Title"]` y usa el layout que corresponda al contexto público, autenticado o de acceso. Reutiliza `Views/Shared` y los servicios de `Services/Layout` al cambiar navegación.
3. Para páginas interactivas, coloca un único contenedor `#app` con `data-page`. Separa filtros, lista, fila y formulario en `Partials/_Nombre.cshtml` cuando tengan responsabilidades propias. Mantén los identificadores de los elementos sincronizados con sus selectores.
4. Usa el nombre de la vista en camelCase para `data-page`, la clave de `wwwroot/js/app/routes.js` y el archivo `*Page.js` correspondiente. `app/main.js` espera que el módulo exporte por defecto un objeto con `init`. Evita registrar un segundo arranque global.
5. Comprueba el recorrido completo. Por ejemplo, `Views/GestionInvestigacion/AreasConocimiento/AreasConocimientoPage.cshtml` declara `areasConocimientoPage`, que carga `wwwroot/js/pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js`.

## JavaScript y datos

Desde `wwwroot/js/`, usa nombres camelCase, importaciones relativas con extensión `.js` y la indentación local de dos espacios.

| Archivo | Responsabilidad |
| --- | --- |
| `pages/<dominio>/<modulo>/*Page.js` | Coordinar estado, eventos, llamadas al servicio y actualización de la vista. |
| `*Component.js` del módulo | Encapsular selectores, renderizado y eventos. Recibir callbacks para comunicar acciones a la página. |
| `components/ui/` | Compartir alertas, indicadores de carga, estados vacíos y controles reutilizables. |
| `services/<dominio>/*Service.js` | Construir la petición con `API_ROUTES` y `infrastructure/apiClient.js`. Devolver a la página los datos que consume. |

- Las lecturas simples suelen devolver `response.data`. Conserva los metadatos si hay paginación. Una respuesta 204 carece de cuerpo. Revisa el contrato antes de leer datos en altas y actualizaciones.
- `apiClient` centraliza la URL base, el indicador global y `error.userMessage`. Reutiliza `alertUI` y `MESSAGES` para comunicar resultados. Mantén el manejo de transporte en `infrastructure/httpClient.js`.
- Para filas dinámicas, clona el `<template>` del parcial, usa `textContent` para datos externos y limpia el contenedor antes de renderizar. Evita duplicar manejadores tras recargar la lista.
- Confirma eliminaciones. Bloquea envíos repetidos y restaura el botón en `finally`. Ante un fallo de guardado conserva los valores del formulario. Distingue un error al guardar de un error al recargar.

## Estilos y comprobación

Reutiliza utilidades Bootstrap y variables de `wwwroot/css/base/variables.css`. Ubica estilos por alcance en `base`, `layout`, `components` o `pages`. Comprueba los imports de `site.css` y la sección `Styles` del layout para cargar cada hoja una sola vez. Limita los selectores específicos al módulo.

En una página modificada revisa consola y red, carga inicial, lista vacía, filtros y errores. Si hay edición, valida alta, cambio, cancelación y recuperación tras fallo. Comprueba etiquetas, foco con teclado y ancho móvil. Para cambios de permisos prueba también el acceso directo a la URL.
