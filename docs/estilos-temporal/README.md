# Bitácora temporal del refactor de estilos

## Convenciones para las siguientes iteraciones

- Bootstrap en Razor controla contenedores, filas, columnas, flex, alineación, espaciado, visibilidad y tamaños disponibles. El CSS propio no repite esas declaraciones.
- BEM para estilos propios: bloque, bloque__elemento y bloque--modificador. Revisar selectores de JavaScript y clases de estado antes de renombrar. Las clases de Bootstrap conservan sus nombres.
- ITCSS ordena de lo general a lo específico. Variables en base, apariencia compartida en components, estilos del marco en layout y excepciones de una pantalla en pages. Revisar el orden real de carga en site.css y la sección Styles.
- El CSS propio define colores, tipografía, bordes, sombras, estados y animaciones. Registrar cualquier restricción de tamaño o comportamiento que las utilidades instaladas no expresen sin cambiar el diseño.
- Anotar en esta bitácora los archivos afectados, decisiones, pruebas ejecutadas y pendientes al cerrar cada fase.

## Limpieza previa

Se eliminaron nueve hojas sin referencias de pages/tickets y pages/tecnico. La limpieza de selectores heredados en componentes compartidos queda para su fase.

## Fase 1 · Layout compartido

- _LayoutPage.cshtml define con Bootstrap flex, altura del contenedor, scroll del contenido, espaciado y posición del fondo móvil. Se retiró min-vw-0, que no existe en el Bootstrap local.
- app-shell.css usa una sola medida de 280 px para el ancho y desplazamiento de la barra. Se conservó CSS para el anclaje móvil, la animación y la visibilidad del menú, además del tamaño del botón y min-width: 0 en la zona principal. El fondo móvil queda por encima del contenido y por debajo de la barra.
- Se retiró overflow: hidden global de html y body. El desbordamiento se controla dentro del marco autenticado.
- sidebar.css y header.css pierden reglas duplicadas de flex, alineación, altura o espaciado. Se mantienen los selectores que usa sidebar.js y los estilos interiores que requieren revisar cada elemento en una iteración posterior.
- Comprobación estática de utilidades locales y git diff --check. Build y pruebas .NET detenidos por NU1301 al restaurar desde NuGet. Node no tenía versión activa al intentar ejecutar la suite JS.
- Pendiente en navegador: abrir y cerrar el menú en móvil y escritorio, cerrar con fondo y Escape según comportamiento existente, revisar cambio alrededor de 768 px, scroll interno, contenido ancho y scroll de páginas públicas largas.

## Fase 2 · Base visual

- `base/variables.css` define el azul institucional y su variante hover como canales RGB. Los colores completos y las variantes con opacidad parten de esos mismos valores.
- `base/bootstrap-overrides.css` conecta esos tokens con el color primario, los enlaces, los fondos y bordes suaves y el anillo de foco de Bootstrap. Al incorporar otro color de marca o estado, comprobar los formatos RGB y opacos que consume Bootstrap.
- `base/reset.css` delega el modelo de caja, el margen inicial y los estilos de cuerpo en Bootstrap. Conserva el suavizado tipográfico y el foco visible. `base/typography.css` mantiene la escala de títulos del proyecto y delega en Bootstrap su margen superior.
- La revisión de colores fijos en componentes y pantallas queda para las fases 3 y 4. Mantener la secuencia Bootstrap → variables y base propias → componentes → estilos de página.
- Verificación estática: `git diff --check` y comprobación de las reglas y variables en el Bootstrap local. Pendiente verificar en navegador el color de enlaces normal y hover, los estados primarios, el foco con teclado y el desplazamiento en páginas públicas largas.

## Fase 3 · Componentes compartidos

- El indicador global usa utilidades Bootstrap en _LayoutBase.cshtml para ocupar la pantalla y centrar el spinner. La hoja conserva el fondo y la prioridad de superposición. Comprobado que d-none prevalece sobre d-flex en el Bootstrap local.
- El multiselect conserva sus clases BEM y su cuadrícula adaptable. Las utilidades del marcado generado controlan espaciado, alineación y scroll. El tamaño máximo de la lista y el ancho mínimo de sus columnas siguen en CSS.
- Alertas recuperan el flujo normal de Bootstrap. Formularios y botones reutilizan las transiciones compartidas cuando son idénticas. Formularios, badges y chats toman el RGB de marca. Se retiró el bloque de tarjetas de tickets sin consumidores.
- Se añadió querySelectorAll al DOM simulado de las pruebas de arranque para representar una página sin multiselects. Suite JavaScript: 219 de 219. Build y pruebas .NET bloqueados por NuGet (NU1301).
- Pendiente en navegador: verificar foco, cambios de selección, validación, alertas con enlaces y aparición y ocultación del indicador de carga. Revisar form-text, el espaciado específico de SweetAlert y los estilos propios de cada vista al adaptar su marcado.

## Fase 4 · Vistas Razor

- Acceso: los nombres propios de la página y del panel usan BEM. El panel toma el espaciado de sus utilidades Bootstrap y el botón de copia usa un atributo de datos como selector. El layout de autenticación aporta el único elemento main.
- Layout público: la tarjeta usa la cuadrícula responsive en lugar de un ancho máximo fijo.
- Revisión Académica: el formulario de aprobación es el contenido del modal desplazable de Bootstrap. Las cabeceras de detalle usan el ancho estándar o el ancho automático, el texto auxiliar usa small y la tarjeta de asignación usa el desplazamiento superior de sticky-top.
- La búsqueda estática no encontró atributos style ni bloques style en Razor. JavaScript pasó 219 de 219. La restauración .NET volvió a fallar por acceso a NuGet. Pendiente comprobar en navegador el acceso, la tarjeta pública a distintos anchos, el desplazamiento y envío del modal de aprobación, las columnas y la tarjeta lateral.

## Fase 5 · Verificación integral

- Los 28 imports de site.css existen y son únicos. Razor no contiene estilos en línea y git diff --check pasó.
- La restauración desde el caché local de NuGet permitió compilar toda la solución con cero errores y cero advertencias. Se ejecutó el ensamblado unitario con dotnet vstest y pasaron las 579 pruebas. La suite JavaScript pasó 219 de 219.
- La aplicación arrancó en localhost. El entorno bloqueó las solicitudes al puerto local y la herramienta de uso del equipo no encontró un navegador disponible. No se validó visualmente la aplicación.
- Antes del cierre, comprobar en navegador acceso y vistas públicas en móvil y escritorio, menú lateral con Escape y scroll, foco de formularios, indicador de carga, multiselect y modal de aprobación. Usar datos de prueba para el flujo autenticado.

## Auditoría de cobertura Razor

- Alcance: los 95 archivos .cshtml del proyecto. Incluye Auth (2), Dashboard (1), General (4), Gestión Académica (17), Gestión de Investigación (13), Gestión de Usuarios (13), Herramientas (5), Revisión Académica (29), Shared (9) y los dos archivos de configuración Razor.
- Se cruzaron clases literales con Bootstrap local, CSS propio y consumidores JavaScript. Se retiraron clases de página y de acciones sin consumidores, conservando data-page, data-action y los selectores que sí se usan. Se cambió fw-extrabold por fw-bold en las tres páginas de error.
- Los tres layouts aportan main. Se corrigieron los main anidados de Asignaciones, Revisiones, Usuarios y Perfiles. La barra lateral y el encabezado usan nombres BEM propios. Bootstrap maneja alineación y espaciado de navegación y avatar. Las dimensiones y estados específicos siguen en sus hojas de layout.
- Build correcto sin advertencias y 219 de 219 pruebas JavaScript. La auditoría estática no detectó atributos style o bloques style en las vistas. Se mantiene pendiente la revisión en navegador, incluida la comprobación de textos largos y foco en la barra lateral.
- El inventario cubre Razor e identifica sus dependencias en JavaScript. El HTML generado exclusivamente en JavaScript queda fuera de esta auditoría.

## Ajuste de tokens y espaciados del sidebar

- El espaciado, la alineación y los separadores del menú se componen con utilidades Bootstrap en Razor. Las alturas fijas de los enlaces se eliminaron. Los textos pueden envolver dentro del espacio disponible.
- La tipografía y las transiciones consumen tokens existentes. El ancho del panel, el tamaño del botón, las capas y el efecto del fondo están en variables.css. Son medidas del comportamiento del panel, no una escala paralela de espaciado.
- La posición móvil y el desplazamiento animado al plegar el panel se conservan en CSS. El media query usa el límite de md de Bootstrap y coincide con el de sidebar.js. Las variables CSS no pueden sustituir ese literal dentro del media query.
- Para las siguientes pasadas, usar primero las utilidades de Bootstrap para estructura y espaciado. Reutilizar tokens visuales. Añadir un token a variables.css solo si la medida o el color tiene una función concreta. Queda pendiente revisar en navegador textos largos, foco y plegado del menú.

## Auditoría de valores del CSS propio

- Se recorrió todo wwwroot/css. Los valores de color, tipografía, bordes, opacidad, foco, capas, animación y medidas de componentes se concentran en base/variables.css o consumen variables existentes del Bootstrap local. Se definió radius-xl, que el acceso ya usaba.
- SweetAlert recibe el padding mediante utilidades Bootstrap en sus integraciones de alertas y sesión. El texto auxiliar vuelve a usar el espaciado de Bootstrap. Se retiró file-preview.css y su import tras comprobar que no había consumidores.
- Se conservan literales que describen estructura o comportamiento CSS, como el breakpoint de md, la geometría y las posiciones de una animación, y los extremos de opacidad. Los estados visuales con valores intermedios usan tokens.
- Se comprobaron los 27 imports, las referencias a variables propias y de Bootstrap, git diff --check y las 219 pruebas JavaScript. Pendiente revisión visual de los diálogos SweetAlert y del contraste y el foco de los componentes.

## CSS consumido por JavaScript

- Se cruzaron las clases creadas y modificadas desde wwwroot/js con el CSS propio, Bootstrap y las clases usadas como anclas de DOM. Los indicadores de prioridad, estados, vacíos y SweetAlert usan nombres BEM o variantes visuales existentes. Las anclas de propuestas permanecen porque sus consultas dependen de ellas.
- El HTML generado desde Revisores y Similitud dejó de emitir estilos en línea. El avatar de revisor usa una medida con nombre en variables.css y las columnas de la tabla usan su reparto natural. El multiselect conserva sus clases BEM y las utilidades Bootstrap que se añadieron antes.
- No quedan atributos style ni asignaciones style en el JavaScript propio. La suite JavaScript pasó 219 de 219. Pendiente revisar visualmente el tamaño del avatar, las tablas de similitud y los diálogos SweetAlert.

## Fase siguiente

6. Cierre: extraer solo las convenciones vigentes a la documentación permanente y eliminar esta carpeta temporal después de verificar.

## Mapa de utilidades visuales de Bootstrap

- `bootstrap-overrides.css` conecta primary, secondary, success, warning, danger, info, light y dark con los tokens de `variables.css`. Cada estado incluye color base, canales RGB, texto destacado, fondo y borde suaves. `text-muted` y `text-body-secondary` comparten el token de texto secundario.
- Se contrastaron las utilidades de color presentes en Razor y JavaScript con el Bootstrap local. Las clases `text-*`, `bg-*`, `text-bg-*` y `border-*-subtle` usadas por la aplicación están disponibles. El mapa ahora cubre sus colores semánticos.
- Se eliminó `base/utilities.css` y sus clases sin consumidores. También se retiraron las utilidades tipográficas propias `text-xs`, `text-sm`, `text-md`, `text-lg`, `text-secondary-custom`, `text-tertiary-custom` y `text-accent`, que no aparecían en Razor ni JavaScript.
- Los estilos BEM de componentes conservan su propia apariencia. Revisar en navegador contraste, estados y superficies de los temas antes de cerrar la documentación temporal.

## Última pasada de verificación

- Se revisaron el layout compartido, el mapa de colores, las clases usadas por JavaScript y las vistas Razor. No se encontraron estilos en línea. Los 26 imports de `site.css` existen y las variables CSS referenciadas están definidas.
- `dotnet build AGPTUG.slnx --no-restore` terminó con cero errores y advertencias. Las 219 pruebas JavaScript pasaron y `git diff --check` no informó errores.
- La herramienta de navegador no dispone de un navegador ni de acceso al equipo en esta sesión. La revisión visual de acceso, páginas públicas, sidebar, formularios, modal de aprobación y colores queda pendiente. Esta limitación impide afirmar que la fase visual esté verificada.
- Se conserva esta carpeta temporal para continuar la comprobación y registrar cualquier ajuste visual posterior.

## Propuesta visual aplicada desde [replica.html](../visual/replica.html)

- Los listados principales reúnen visualmente filtros y tabla en una sola superficie mediante utilidades Bootstrap de bordes y radios. Las búsquedas, selectores y botones de filtros usan la variante compacta; los formularios de los modales conservan su tamaño normal.
- Las tablas Razor usan `table-sm` para reducir altura de filas sin disminuir el texto del cuerpo. También se ajustó la tabla generada por JavaScript para resultados de similitud. Los encabezados de tabla pequeños reutilizan `--font-size-xs` y los controles compactos usan una altura mínima con nombre en `variables.css`.
- El layout autenticado usa menos espacio vertical en el encabezado y adapta el margen interior según el ancho de pantalla. No se añadieron cifras ni operaciones CRUD ficticias al sistema real.
- Comprobar en navegador listados con filtros vacíos y activos, tablas largas y anchas, paginación, modales y ancho móvil antes de cerrar la fase visual.
- Verificación de esta iteración: `dotnet build AGPTUG.slnx --no-restore` terminó sin errores ni advertencias; las 219 pruebas JavaScript pasaron. La inspección en navegador del sistema autenticado sigue pendiente.

## Ajuste de altura de filas

- En las tablas activas, los datos que aparecían bajo el valor principal tienen columnas con encabezado propio: ID en Usuarios, Ciclos, Áreas, Líneas y Propuestas; perfil docente y cada correo en Usuarios; cédula en Perfiles docentes y Revisores; versión en Revisiones; y ambos correos en Estudiantes.
- Las colecciones de participantes y los botones de Revisiones se muestran en una misma línea cuando hay espacio. Las tablas conservan `table-responsive` para anchos menores. Se actualizaron los `colspan` de carga de Estudiantes, Revisores y la fila expandida de Líneas.
- Se conservan las clases y atributos que consume JavaScript. La plantilla `_AsignacionItem.cshtml` no tiene consumidor en el sistema actual; la tabla de Asignaciones se genera desde `asignacionesListComponent.js`.
- Verificación: 219 pruebas JavaScript aprobadas y compilación de la solución sin advertencias usando `BaseOutputPath=obj/verify-bin/`. La salida normal estaba bloqueada por una instancia de `AGPTUG.Web` en ejecución. El navegador no estuvo disponible para inspección visual.

## Capa estética institucional

- Se refinó la paleta UG sin cambiar la estructura de las páginas: navegación azul profundo con gradiente, superficie de contenido blanca sobre fondo azul grisáceo, acento cian y una jerarquía más clara en el encabezado.
- Los tokens de `base/variables.css` concentran superficies, gradientes, bordes y sombras. Los componentes compartidos consumen esos tokens para tarjetas, tablas, formularios, botones, encabezado, barra lateral y modales. Bootstrap sigue gestionando el layout y los espacios.
- La marca lateral presenta las iniciales UG y el nombre de la universidad; conserva el enlace y las anclas existentes. No se alteraron rutas, datos ni lógica de las páginas.
- Pendiente para aprobación visual: contrastar la vista real del menú, tablas, formularios, estados de foco y modales en escritorio y móvil. Las variables y contrastes de texto principales se comprobaron estáticamente.
- Comprobaciones: contraste estático de marca sobre blanco 7,59:1, texto secundario sobre blanco 6,39:1 y texto lateral sobre azul oscuro 9,06:1; variables CSS referenciadas definidas; compilación de la solución sin errores ni advertencias con salida separada. La instancia de `AGPTUG.Web` mantenía bloqueada la salida normal.
