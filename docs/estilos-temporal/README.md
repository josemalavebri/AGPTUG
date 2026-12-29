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

## Fase siguiente

6. Cierre: extraer solo las convenciones vigentes a la documentación permanente y eliminar esta carpeta temporal después de verificar.
