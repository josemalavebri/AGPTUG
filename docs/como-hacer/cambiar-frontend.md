# Frontend de AGPTUG

Rutas relativas a `src/AGPTUG.Web`. La aplicación usa vistas MVC Razor, Bootstrap 5, Bootstrap Icons y módulos JavaScript nativos.

Para paleta, jerarquía y ejemplos de componentes, consulta la [guía visual](../referencia/guia-visual.html). Implementa las variantes con tokens de [variables.css](../../src/AGPTUG.Web/wwwroot/css/base/variables.css) y verifica que la guía refleje los componentes nuevos o modificados.

## Cómo añadir una página

1. Localiza el controlador MVC por dominio y módulo en `Controllers/View/<Dominio>/` o `Controllers/View/<Dominio>/<Modulo>/`, según la estructura existente. Sigue `BaseViewController` y usa el nombre del módulo para identificar el controlador. La acción indica la vista con una ruta explícita `~/Views/…`. Revisa `Infrastructure/Routes/RouteConfig.cs` cuando cambie la navegación. Los endpoints de datos se ubican en `Controllers/Api/`.
2. En `Views/<Dominio>/<Modulo>/`, nombra la vista principal `<Modulo>Page.cshtml` y las vistas adicionales según su acción o contexto, con sufijo `Page.cshtml`. Define `ViewData["Title"]` y `ViewData["Description"]` en cada página. El layout autenticado muestra ambos valores mediante `_PageHeader.cshtml`; evita repetir el título y la descripción en el cuerpo de la vista. Usa el layout que corresponda al contexto público, autenticado o de acceso y conserva los encabezados propios de las páginas públicas. Reutiliza `Views/Shared` y los servicios de `Services/Layout` al cambiar navegación.
3. Para páginas interactivas, coloca un único contenedor `#app` con `data-page`. Separa filtros, lista, fila y formulario en `Partials/_Nombre.cshtml` cuando tengan responsabilidades propias. Mantén los identificadores de los elementos sincronizados con sus selectores.
4. Usa el nombre de la vista en camelCase para `data-page`, la clave de `wwwroot/js/app/routes.js` y el archivo `*Page.js` correspondiente. `app/main.js` espera que el módulo exporte por defecto un objeto con `init`. Evita registrar un segundo arranque global.
5. Comprueba el recorrido completo. En Áreas de Conocimiento, `Controllers/View/GestionInvestigacion/AreaConocimientoController.cs` sirve `Views/GestionInvestigacion/AreasConocimiento/AreasConocimientoPage.cshtml`. Su clave `areasConocimientoPage` carga `wwwroot/js/pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js`. El endpoint de datos vive en `Controllers/Api/GestionInvestigacion/AreasConocimientoController.cs`.

## JavaScript y datos

Las etiquetas asociadas a campos editables mediante `for` muestran «(obligatorio)» cuando el control tiene `required` y «(opcional)» en los demás casos, también fuera de un elemento `<form>`. El inicio de sesión, los buscadores y los filtros no muestran indicador. En grupos opcionales marcados con `data-requirement-group`, indica la condición solo en el título del grupo. Usa `data-hide-requirement` en una etiqueta cuando el indicador no aporta información, como en controles de consulta que siempre tienen una opción inicial. El indicador compartido sigue los cambios dinámicos de `required`; conserva el atributo HTML sincronizado con las reglas del formulario.

Para el correo institucional, conserva la etiqueta «Correo institucional» y el [nombre JSON vigente](../referencia/contratos-y-seguridad.md#edición-y-baja-lógica).

Los campos `<select multiple>` se presentan como casillas mediante `multiSelectChoices`. El componente conserva el select como fuente de los valores y sus eventos `change`, para que el formulario y sus validaciones sigan leyendo los identificadores seleccionados.

### Listados, orden y paginación

Sitúa «Ordenar por» a la derecha de los filtros y reutiliza `Views/Shared/_SortFilter.cshtml`. El control ofrece `Desc` («Más reciente», inicial) y `Asc` («Más antiguo»). `components/data/sorting.js` lee la dirección, la restablece a `Desc` y permite descartar respuestas anteriores. El servicio JavaScript envía `orden` en todas las consultas de listado mediante `apiClient.getParams`.

### Pie y estado de paginación

Usa `Views/Shared/_Pagination.cshtml` con una etiqueta accesible propia y selectores relativos a `data-pagination`. El tamaño inicial es 10, con opciones 10, 20 y 50. `ViewData["PaginationAllow100"]` habilita 100 para Históricas.

`components/data/pagination.js` representa rango, total filtrado y botones Anterior, Siguiente y números. Marca la página activa con `aria-current="page"`. Para muchas páginas muestra la primera, la última y hasta dos vecinas a cada lado, con puntos suspensivos. El vacío muestra «0 registros». El selector permanece visible y la navegación se oculta con menos de dos páginas.

Búsqueda, filtros, orden y tamaño vuelven a la página 1. Navegar conserva los criterios. «Limpiar» restablece los controles y cancela la búsqueda diferida cuando exista. Las colecciones auxiliares de formularios y los indicadores conservan todos sus datos.

| Modalidad | Uso actual | Responsabilidad |
| --- | --- | --- |
| Servidor | Usuarios y Propuestas Históricas | Enviar criterios, página y tamaño. SQL filtra, cuenta, ordena y aplica Skip/Take. Validar metadatos antes de sustituir filas, descartar respuestas atrasadas y consultar la última página válida si disminuye el total. |
| Local | Áreas, Ciclos, Estudiantes, Perfiles Docentes, Propuestas, Pilotos, Asignaciones, Revisiones y Revisores | Filtrar la colección completa antes de pasarla a `components/data/localPagination.js`. El componente calcula total y páginas y entrega las filas visibles al renderizador existente. |
| Varias tablas | Seguimiento | Cada tabla tiene contenedor y estado propios. Los indicadores usan la respuesta completa. |
| Selección | Asignar revisor | Cargar todas las páginas de usuarios con perfil docente en lotes de 100, aplicar la elegibilidad existente y paginar los candidatos en memoria. Conservar la selección al navegar. |
| Resultados progresivos | Similitud | Paginar en memoria y conservar página y tamaño durante las actualizaciones. Reiniciar la página al comenzar otra búsqueda. |

La adopción excluye Líneas y Sublíneas de Investigación, fichas de detalle, participantes y tablas de modales. El historial de detalle tampoco usa este componente.

El renderizado local usa `reset: true` por defecto. `reset: false` permite conservar y ajustar la página a la última válida. Tras una baja, los listados locales que usan el valor por defecto vuelven a la primera página al recargar.

Desde `wwwroot/js/`, usa nombres camelCase, importaciones relativas con extensión `.js` y la indentación local de dos espacios.

Para formularios con varias reglas, ubica las reglas básicas reutilizables en `components/ui/forms/` y la composición de campos en un archivo `*FormValidation.js` del módulo. El componente del formulario conserva el DOM, los eventos y la presentación de errores. Las comprobaciones del cliente orientan al usuario; el backend valida el envío completo.

En formularios con validación inmediata, los eventos `input` y `change` actualizan solo el campo editado: muestran su error local o `is-valid` cuando contiene un valor que cumple las reglas. Los campos opcionales vacíos permanecen neutros. Al enviar, representa todos los errores locales; después conserva la presentación de errores del servidor, incluidas las comprobaciones que requieren consultar datos persistidos.

| Archivo | Responsabilidad |
| --- | --- |
| `pages/<dominio>/<modulo>/*Page.js` | Coordinar estado, eventos, llamadas al servicio y actualización de la vista. |
| `*Dom.js` del módulo | Obtener las referencias del documento para la página y sus componentes. |
| `*Component.js` del módulo | Gestionar su estado, renderizado y eventos con las referencias recibidas. Comunicar acciones y errores mediante callbacks. |
| `components/ui/` | Compartir alertas, indicadores de carga, estados vacíos y controles reutilizables. |
| `services/<dominio>/*Service.js` | Construir la petición con `API_ROUTES` y `infrastructure/apiClient.js`. Devolver a la página los datos que consume. |

### Selectores modales de formularios

Estudiantes, piloto anterior y usuario para crear un perfil docente comparten `components/ui/forms/searchSelectorModal.js`. Al abrir, limpiar o escribir menos de dos caracteres muestran hasta cinco candidatos recientes; desde dos caracteres buscan con una espera de 350 ms. El límite es de cinco resultados, sin paginación. El componente comparte carga, vacío, error, selección y descarte de respuestas atrasadas, también al cerrar. Si `onSelect` devuelve explícitamente `false`, conserva el modal abierto y permite reintentar; los callbacks que no devuelven un valor mantienen el cierre habitual.

Cada selector proporciona la consulta o filtrado del catálogo, la presentación de filas y la aplicación de la selección al formulario. Conserva sus reglas de elegibilidad antes de limitar resultados y el orden reciente de su origen. El catálogo de usuarios disponibles se ordena por fecha de creación del usuario e ID como desempate; se conserva completo para los demás consumidores del formulario.

Cuando el modal es la vía de selección, el campo del formulario es de solo lectura y muestra únicamente la selección actual. El formulario envía el identificador, no la etiqueta visible. Si la selección es opcional y editable, incluye una acción para quitarla.

Los selectores usan las referencias DOM `initial`, `loading`, `results`, `empty` y `error`, preparadas en el archivo `*Dom.js`. Presentan un buscador etiquetado con máximo de 100 caracteres, «Limpiar», un indicador de carga pequeño con texto accesible, error con `role="alert"` y «Cerrar» como acción secundaria de borde neutro. Cada adaptador valida también sus controles y destinos de selección antes de registrar eventos.

### Patrón de inicialización de páginas

Las páginas de `pages` y la página de similitud de `hub` usan inicialización explícita. Áreas de Conocimiento sigue siendo la referencia para un catálogo pequeño:

- Exporta `default { init }`. `app/main.js` llama a `init`; importar el módulo no debe consultar el DOM, crear modales ni registrar eventos.
- Obtén las referencias en el archivo `*Dom.js` desde la página. Sus métodos `init<Modulo>Dom(root)` devuelven el DOM preparado, incluidos los componentes hijos. Comprueba las referencias con `validateDom(dom)` antes de inicializar componentes o registrar eventos. La validación devuelve un booleano, sin errores ni alertas por elementos ausentes; delega también en los validadores de los componentes y comprueba las plantillas necesarias. Los parciales de modales y plantillas pueden estar fuera de `#app`.
- Escribe cada componente como un módulo con métodos a nivel del archivo, secciones comentadas y `export default { init, ...metodosPublicos }`. Su `init` recibe directamente el DOM preparado por la página, valida las referencias que necesita, crea su contexto y registra sus propios eventos. No añadas un `initDom` que solo copie referencias recibidas. Devuelve el contexto o `null` si no puede inicializarse. Los métodos públicos reciben ese contexto explícitamente.
- La página coordina los componentes desde `initComponents`. Recibe desde `init` el documento, los servicios, los mensajes y las integraciones; pasa a cada componente sus referencias, dependencias y callbacks. Los componentes funcionan sin importar la página ni acceder a su estado.
- Usa un contexto explícito con `dom`, `dependencies`, `state`, los contextos de componentes hijos y `onError`. Los componentes reciben `init(dom, dependencies, onError, ...opciones)`; sus métodos públicos reciben el contexto devuelto. Conserva los callbacks de selección y filtrado en las opciones del componente. Evita fábricas que encierren todos los métodos y copias de referencias DOM dentro del estado.
- `app/main.js` inicializa cada página una sola vez por documento. La navegación MVC carga un documento completo; las recargas de datos llaman al método de carga y no vuelven a ejecutar `init` ni a registrar eventos.
- Escribe `init` e `initEvents` como una secuencia vertical de llamadas, comprobaciones y retornos. Extrae callbacks largos a manejadores con nombres que describan la acción. Usa `initEvent` cuando solo registres un evento.
- Aplica el mismo orden vertical a las cargas y acciones: sitúa primero los métodos que coordinan el flujo y deja el detalle en operaciones específicas. Agrupa por separado el renderizado, las llamadas a servicios, la integración con componentes externos o el navegador y las utilidades internas.
- En los métodos de coordinación, agrupa cada paso en una operación con nombre. Si devuelves el resultado de una llamada, asígnalo primero a una variable y escribe el `return` en su propia línea. Escribe las salidas tempranas en bloques.
- Separa con comentarios las secciones de dependencias, DOM, helpers internos, renderizado, acciones, eventos e inicialización según las responsabilidades de cada archivo.
- Mantén JavaScript sin anotaciones de tipos ni comprobación de TypeScript. Los validadores devuelven booleanos; las acciones devuelven resultados que distinguen cancelación, validación, bloqueo y fallo de petición. El renderizado puede no devolver un valor.
- La página coordina servicios y callbacks; los componentes gestionan su interfaz. La recarga de datos reutiliza los manejadores ya registrados.
- Separa el fallo de una escritura del fallo de la consulta posterior. Un guardado confirmado debe cerrar el formulario; un guardado fallido debe conservar los valores y restaurar el botón.
- Los bloqueos de envíos y eliminaciones viven en el contexto y se liberan en `finally`; no son registros de inicialización ni cachés entre documentos. Los identificadores de petición permiten descartar respuestas y errores de búsquedas anteriores. Conserva las cachés de datos que requiere el módulo, como las sublíneas ya consultadas durante la visita.
- En similitud, crea la conexión SignalR desde `init`, pásala a las acciones y registra sus eventos explícitamente. El estado de resultados pertenece a esa página. Importar sus módulos no debe abrir conexiones ni acceder al DOM.

### Tratamiento compartido de errores

Consulta el [formato HTTP de los errores de validación](../referencia/contratos-y-seguridad.md#errores-de-validación).

- `main.js` prepara `errorHandlerComponent` y pasa `handleError` a `page.init`. Atiende fallos de importación, arranque y resultados fallidos sin `handled`. Una clave `data-page` desconocida se considera fallo de inicialización; las vistas públicas de error registradas en `publicPages` pueden no tener módulo.
- Cada página delega los fallos en `handleError(error, opciones)` mediante su callback `onError` y devuelve el resultado atendido. El gestor indica `handled` para evitar una segunda alerta desde `main`. La página conserva las decisiones del flujo y las confirmaciones y mensajes de éxito; los componentes reciben `onError` desde su página.
- Para guardar un formulario, pasa `renderValidation` al gestor. Solo los errores `Validation` con estado 400 o sin estado HTTP se representan como validación. `validationErrors.js` muestra los campos reconocidos y un resumen dentro del formulario para los demás; una validación atendida no genera alerta. Un estado incompatible, como 401 o 403, conserva su categoría HTTP.
- En formularios con objetos anidados, asocia la ruta JSON completa (por ejemplo, `perfilDocente.tituloTercerNivel`) al campo correspondiente para presentar el error junto al control.
- `errorMessages.js` selecciona exclusivamente mensajes de `MESSAGES` según código o estado HTTP. No muestra directamente `message` ni `userMessage`. Los detalles de errores internos, persistencia e infraestructura se sustituyen por mensajes de su categoría; un error desconocido usa `MESSAGES.ERROR.GENERIC`.
- `apiClient` conserva el error original en `cause` y añade un `userMessage` seguro para los consumidores existentes. También normaliza errores nulos, primitivos u objetos no modificables.
- Concentra los `try/catch` en llamadas al servicio, entradas de eventos e inicialización de la página. Los helpers, renders e inicializadores de componentes dejan propagar los errores; no captures únicamente para volver a lanzar. Usa retornos tempranos para validación, cancelación, acciones bloqueadas y resultados fallidos.
- En el límite que atiende un fallo interno, usa `errors.createClientError(cause)` de `infrastructure/errors.js`. Crea un `Error` con código `ClientError`, conserva la causa original y permite que el gestor muestre `MESSAGES.ERROR.GENERIC`. Los `finally` restauran el estado de envío o eliminación.
- Los eventos posteriores a `init` tienen otra pila de ejecución: sus manejadores capturan el fallo y lo comunican a la página mediante `onError`, pasando el mismo `ClientError`. Solo la página recibe `handleError` desde `main`. Cancelaciones y acciones bloqueadas devuelven resultados normales, sin alertas.
- Si falla la alerta compartida, el gestor puede usar la alerta nativa recibida desde `main` para mostrar el mensaje más genérico. El resultado distingue `handled` (error procesado) de `displayed` (mensaje presentado); si ambas alertas fallan, devuelve `displayed: false` sin volver a lanzar ni provocar otro intento desde `main`.
- Las cargas de listados comprueban el formato antes de reemplazar el estado y atienden también los fallos de renderizado. Un fallo de consulta o renderizado posterior a guardar conserva el resultado de escritura correcto y devuelve `reloaded: false`.

- Las lecturas simples suelen devolver `response.data`. Conserva los metadatos si hay paginación. Una respuesta 204 carece de cuerpo. Revisa el contrato antes de leer datos en altas y actualizaciones.
- `apiClient` centraliza la URL base, el indicador global y `error.userMessage`. Reutiliza `alertUI` y `MESSAGES` para comunicar resultados. Mantén el manejo de transporte en `infrastructure/httpClient.js`.
- Para filas dinámicas, clona el `<template>` del parcial, usa `textContent` para datos externos y limpia el contenedor antes de renderizar. Evita duplicar manejadores tras recargar la lista.
- Confirma eliminaciones. Bloquea envíos repetidos y restaura el botón en `finally`. Ante un fallo de guardado conserva los valores del formulario. Distingue un error al guardar de un error al recargar.

Consulta [Pruebas](verificar-cambios.md#javascript-navegador-y-python) para ejecutar la suite JavaScript y conocer sus límites.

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
