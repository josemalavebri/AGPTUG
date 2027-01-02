# Frontend de AGPTUG

Rutas relativas a `src/AGPTUG.Web`. La aplicación usa vistas MVC Razor, Bootstrap 5, Bootstrap Icons y módulos JavaScript nativos.

Para paleta, jerarquía y ejemplos de componentes, consulta la [guía visual](../referencia/guia-visual.html). Implementa las variantes con tokens de [variables.css](../../src/AGPTUG.Web/wwwroot/css/base/variables.css) y verifica que la guía refleje los componentes nuevos o modificados.

## Cómo añadir una página

1. Localiza el controlador MVC por dominio y módulo en `Controllers/View/<Dominio>/` o `Controllers/View/<Dominio>/<Modulo>/`, según la estructura existente. Sigue `BaseViewController` y usa el nombre del módulo para identificar el controlador. La acción indica la vista con una ruta explícita `~/Views/…`. Revisa `Infrastructure/Routes/RouteConfig.cs` cuando cambie la navegación. Los endpoints de datos se ubican en `Controllers/Api/`.
2. En `Views/<Dominio>/<Modulo>/`, nombra la vista principal `<Modulo>Page.cshtml` y las vistas adicionales según su acción o contexto, con sufijo `Page.cshtml`. Define `ViewData["Title"]` y `ViewData["Description"]` en cada página. El layout autenticado muestra ambos valores mediante `_PageHeader.cshtml`; evita repetir el título y la descripción en el cuerpo de la vista. Usa el layout que corresponda al contexto público, autenticado o de acceso y conserva los encabezados propios de las páginas públicas. Reutiliza `Views/Shared` y los servicios de `Services/Layout` al cambiar navegación.
3. Para páginas interactivas, coloca un único contenedor `#app` con `data-page`. Separa filtros, lista, fila y formulario en `Partials/_Nombre.cshtml` cuando tengan responsabilidades propias. Mantén los identificadores de los elementos sincronizados con sus selectores.
4. Usa el nombre de la vista en camelCase para `data-page`, la clave de `wwwroot/js/app/routes.js` y el archivo `*Page.js` correspondiente. Sigue el [patrón de inicialización](escribir-javascript.md#patrón-de-inicialización-de-páginas).
5. Comprueba el recorrido completo. En Áreas de Conocimiento, `Controllers/View/GestionInvestigacion/AreaConocimientoController.cs` sirve `Views/GestionInvestigacion/AreasConocimiento/AreasConocimientoPage.cshtml`. Su clave `areasConocimientoPage` carga `wwwroot/js/pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js`. El endpoint de datos vive en `Controllers/Api/GestionInvestigacion/AreasConocimientoController.cs`.

## Formularios y listados

Para implementar la interacción, sigue la [guía de JavaScript](escribir-javascript.md).

Las etiquetas asociadas a campos editables mediante `for` muestran «(obligatorio)» cuando el control tiene `required` y «(opcional)» en los demás casos, también fuera de un elemento `<form>`. El inicio de sesión, los buscadores y los filtros no muestran indicador. En grupos opcionales marcados con `data-requirement-group`, indica la condición solo en el título del grupo. Usa `data-hide-requirement` en una etiqueta cuando el indicador no aporta información, como en controles de consulta que siempre tienen una opción inicial. El indicador compartido sigue los cambios dinámicos de `required`; conserva el atributo HTML sincronizado con las reglas del formulario.

Para el correo institucional, conserva la etiqueta «Correo institucional» y el [nombre JSON vigente](../referencia/contratos-y-seguridad.md#edición-y-baja-lógica).

Los campos `<select multiple>` se presentan como casillas. Consulta la [integración del control](escribir-javascript.md#validación-de-formularios).

### Listados, orden y paginación

Sitúa «Ordenar por» a la derecha de los filtros y reutiliza `Views/Shared/_SortFilter.cshtml`. El control ofrece `Desc` («Más reciente», inicial) y `Asc` («Más antiguo»).

### Pie y estado de paginación

Usa `Views/Shared/_Pagination.cshtml` con una etiqueta accesible propia y selectores relativos a `data-pagination`. El tamaño inicial es 10, con opciones 10, 20 y 50. `ViewData["PaginationAllow100"]` habilita 100 para Históricas.

El pie muestra el rango, el total filtrado y los botones Anterior, Siguiente y números. Marca la página activa con `aria-current="page"`. Para muchas páginas muestra la primera, la última y hasta dos vecinas a cada lado, con puntos suspensivos. El vacío muestra «0 registros». El selector permanece visible y la navegación se oculta con menos de dos páginas.

Búsqueda, filtros, orden y tamaño vuelven a la página 1. Navegar conserva los criterios. «Limpiar» restablece los controles y cancela la búsqueda diferida cuando exista. Las colecciones auxiliares de formularios y los indicadores conservan todos sus datos.

Consulta la [implementación JavaScript de listados](escribir-javascript.md#implementar-orden-y-paginación) para elegir cómo consultar, filtrar y paginar los datos.

## Estilos y comprobación

En páginas de detalle y formularios, presenta la acción de regreso antes del contenido, alineada a la izquierda, con el icono `bi-arrow-left` y el texto «Volver». En los modales con una acción de regreso, colócala al inicio del pie y conserva las demás acciones a la derecha.

Usa `btn-primary` para la acción principal, botones de borde neutro para acciones secundarias y `btn-ghost btn-ghost--row` con fondo azul suave para las acciones compactas de tabla. Al pasar el puntero, estas acciones muestran fondo gris y borde azul. Añade `btn-ghost--danger` a las acciones destructivas de fila: fondo rojo suave en reposo y fondo rojo con icono o texto blanco al pasar el puntero. Reserva `btn-danger` para la confirmación explícita.

Reutiliza utilidades Bootstrap y variables de `wwwroot/css/base/variables.css`. Ubica estilos por alcance en `base`, `layout`, `components` o `pages`. Comprueba los imports de `site.css` y la sección `Styles` del layout para cargar cada hoja una sola vez. Limita los selectores específicos al módulo.

Usa `tabla-datos` sobre la tabla Bootstrap dentro de `table-responsive`. Configura los anchos en las cabeceras con `tabla-datos__col-compacta` para identificadores y acciones, y las variantes `__col-amplia`, `__col-correo` o `__col-roles` para contenido que necesita espacio. Las fichas pueden conservar bordes y las tablas históricas, filas alternadas.

En listados, une acciones, filtros, resultados y paginación con `tabla-listado` y sus elementos compartidos en `components/tables.css`. Mantén los indicadores operativos fuera de esta superficie y conserva los filtros, columnas y acciones de cada módulo.

Para el buscador del listado, usa una etiqueta visible encima de un `input type="search"` con `form-control form-control-sm`, sin `input-group` ni icono antepuesto. Alinea los controles por su borde inferior. Si el listado ya ofrece reinicio, usa el botón secundario compacto «Limpiar», sin icono.

Deja a Bootstrap la cuadrícula, flex, alineación, espaciado, visibilidad y tamaños que ya ofrecen sus utilidades. Usa CSS propio para apariencia, estados y comportamiento que esas utilidades no expresan. Nombra las clases propias de componentes con BEM (`bloque`, `bloque__elemento`, `bloque--modificador`) y revisa sus consumidores JavaScript antes de renombrarlas. Mantén el orden de carga de lo general a lo específico: Bootstrap, tokens y base, layout y componentes, y finalmente estilos de página. Añade tokens a `variables.css` cuando una medida o color tenga una función compartida; conserva literales que describan geometría o comportamiento puntual.

Los colores semánticos de Bootstrap se conectan a los tokens del proyecto en `wwwroot/css/base/bootstrap-overrides.css`. Reutiliza sus variantes de texto, fondo y borde antes de crear utilidades paralelas. Conserva los atributos `data-page`, `data-action` y las clases usadas como anclas por JavaScript al ajustar el marcado.

La navegación usa azul oscuro y una superficie clara para la opción activa. Usa superficies neutras para el contenido, azul para la acción principal y colores semánticos para comunicar estados. La cabecera autenticada aporta el H1 de la página. Para los paneles de resumen destacados, reutiliza `card card--feature`, como en el Dashboard académico.

En una página modificada revisa consola y red, carga inicial, lista vacía, filtros y errores. Si hay edición, valida alta, cambio, cancelación y recuperación tras fallo. Comprueba etiquetas, foco con teclado y ancho móvil. Para cambios de permisos prueba también el acceso directo a la URL.
