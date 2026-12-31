# Estándares de AGPTUG

> Antecedente histórico. Para implementar o verificar cambios actuales usa las guías enlazadas desde [el índice vigente](../README.md); los estados y pendientes de este documento corresponden a aquella fase.

## Estado

- Proyecto 01, fase 02 — Definición de estándares.
- Etapa 1 — Convenciones transversales aprobadas, incluida la nomenclatura de páginas del frontend.
- Etapas 2 a 6 — API y seguridad, servicios y persistencia, contratos y modelo, Razor y JavaScript, y CSS y verificación aprobadas.
- Quedan pendientes de la auditoría detallada los permisos y reglas de validación de cada operación, y el impacto de posibles cambios en la base de datos.

Este documento recoge las convenciones aprobadas para orientar el trabajo futuro. Su aprobación no implica aplicar refactorizaciones a todos los archivos existentes. Los cambios concretos se identificarán en la auditoría y se organizarán en la fase de planificación.

## 1. Organización por dominio dentro de cada capa

**Problema que resuelve.** Una operación distribuida entre capas resulta difícil de localizar si cada capa usa una agrupación distinta.

**Convención.** Organizar controladores, servicios y repositorios por dominio funcional, usando los nombres existentes, como `GestionAcademica`, `GestionInvestigacion`, `GestionUsuarios` y `RevisionAcademica`.

**Justificación y ejemplo.** Áreas de Conocimiento se encuentra en `AGPTUG.Web/Controllers/Api/GestionInvestigacion` y `AGPTUG.Business/Services/GestionInvestigacion`. Esto permite seguir el flujo entre capas sin cambiar los nombres del dominio.

**Excepciones.** `Auth`, `Dashboard` y `Herramientas` pueden conservar su organización cuando respondan a responsabilidades transversales. La ubicación de un módulo existente no se cambia por un motivo exclusivamente estético.

**Impacto al aplicar.** Antes de mover un módulo se revisarán sus consumidores, registros de dependencias, rutas e importaciones. Cada movimiento se planificará como una unidad verificable.

## 2. Correspondencia entre carpeta y namespace

**Problema que resuelve.** Un namespace que no refleja la ubicación del archivo dificulta encontrar el tipo y mantener sus referencias.

**Convención.** En código C# activo, el namespace debe corresponder al proyecto y a las carpetas que contienen el archivo.

**Justificación y ejemplo.** `Persistence/Entities/GestionAcademica/CicloAcademico.cs` declara `AGPTUG.Data.Persistence.Entities.GestionAcademica`.

**Excepciones.** Se conservan los namespaces de migraciones históricas. Los proyectos ubicados dentro de `AGPTUG.Herramientas` utilizan como raíz el nombre de su propio proyecto, no toda la ruta física desde `src`.

**Impacto al aplicar.** Un cambio de namespace requiere actualizar referencias y comprobar la compilación. Si afecta a nombres de tipos persistidos por EF Core, se revisará además el contexto y su snapshot actual antes de planificar el cambio.

## 3. Correspondencia entre archivo y tipo principal

**Problema que resuelve.** Las diferencias entre el nombre de archivo y el tipo principal dificultan las búsquedas y la navegación del código.

**Convención.** El archivo C# lleva el nombre de su tipo principal. Las entidades y DTO que representan un elemento usan singular. Los servicios y repositorios que gestionan colecciones pueden usar plural cuando ese sea el nombre del tipo existente.

**Justificación y ejemplo.** `TipoTrabajoTitulacion.cs` contiene la entidad `TipoTrabajoTitulacion`. `TiposTrabajosTitulacionRepository.cs` contiene `TiposTrabajosTitulacionRepository`, que trabaja sobre registros del catálogo.

**Excepciones.** Los nombres públicos de controladores, rutas y contratos se evalúan con sus consumidores antes de renombrar tipos. Los archivos generados mantienen las convenciones de sus generadores.

**Impacto al aplicar.** Un cambio de nombre se limita al archivo cuando el tipo permanece igual. Si también cambia el tipo, se revisan sus referencias, la inyección de dependencias, los contratos publicados y las pruebas correspondientes.

## 4. Estructura según la responsabilidad del archivo

**Problema que resuelve.** Las subcarpetas innecesarias fragmentan los módulos pequeños y pueden dejar estructuras vacías.

**Convención.** Situar las entidades directamente en `Persistence/Entities/<Dominio>`. Separar servicios y repositorios en `Interfaces` e `Implementations`. Agrupar los DTO por módulo y por propósito, como `Request` y `Response`, cuando la división aporte claridad.

**Justificación y ejemplo.** Las entidades de `GestionAcademica` y `RevisionAcademica` están directamente en sus carpetas de dominio. Áreas de Conocimiento separa las interfaces de sus implementaciones en Business y Data.

**Excepciones.** Un módulo pequeño puede usar menos subcarpetas si la organización sigue siendo clara.

**Impacto al aplicar.** No se crearán carpetas vacías para anticipar trabajo futuro. Antes de mover archivos se revisarán namespaces, imports, configuraciones y consumidores.

## 5. Código compartido con responsabilidad estable

**Problema que resuelve.** La duplicación de una responsabilidad común puede producir comportamientos distintos entre módulos. Una extracción prematura puede acoplar reglas que evolucionan de forma independiente.

**Convención.** Compartir código cuando represente una responsabilidad estable utilizada por distintos módulos. Ubicarlo según su función en `Common`, `Infrastructure`, `Shared` o los componentes comunes de Web.

**Justificación y ejemplo.** `BaseApiController` centraliza formas de respuesta HTTP. `IPersistenceService` reúne operaciones de persistencia y `apiClient.js` concentra aspectos comunes de las solicitudes JavaScript.

**Excepciones.** Una función utilizada en dos páginas puede permanecer en su módulo si depende de reglas específicas. El número de usos, por sí solo, no obliga a extraerla.

**Impacto al aplicar.** Antes de extraer código se identificarán sus consumidores, diferencias de comportamiento y verificaciones necesarias. No se añadirán capas ni dependencias sin un beneficio técnico demostrado.

## 6. Rutas y nombres publicados como contratos

**Problema que resuelve.** Un renombramiento interno puede alterar enlaces, solicitudes HTTP o la inicialización de una página.

**Convención.** Tratar las rutas MVC y API, los nombres JSON, las claves `data-page` y las rutas de importación como contratos con consumidores identificables. Verificar todos sus extremos antes de cambiarlos.

**Justificación y ejemplo.** La vista de Áreas de Conocimiento se sirve desde `AreaConocimientoController` y la API desde `AreasConocimientoController`. La clave `areasConocimientoPage` enlaza la vista con `wwwroot/js/app/routes.js` y su módulo de página.

**Excepciones.** Se conservan diferencias de nombre existentes cuando cumplen funciones distintas o sostienen contratos vigentes. Una corrección de contrato se planifica explícitamente con sus consumidores.

**Impacto al aplicar.** Se comprobarán verbo y URL HTTP, ubicación del identificador, estructura de la respuesta, servicio JavaScript, página, enlaces y permisos del servidor según el cambio.

## 7. Nombres de páginas del frontend

**Problema que resuelve.** Archivos como `Index.cshtml` y claves como `pageAreasConocimiento` no identifican de la misma manera la página y el módulo JavaScript que la inicializa.

**Convención.** Las vistas principales usan `<NombrePagina>Page.cshtml`. La vista principal de un módulo toma el nombre de su carpeta, como `AreasConocimientoPage.cshtml`. Las vistas adicionales incluyen la acción o el contexto, como `CrearPropuestaPage.cshtml` y `RevisionesDetallePage.cshtml`. Su `data-page` y la clave de `routes.js` usan el mismo nombre en camelCase, por ejemplo `areasConocimientoPage`. El módulo JavaScript correspondiente usa el mismo nombre y el sufijo `Page.js`. Los JavaScript de módulos y páginas conservan un sufijo que identifica su responsabilidad, como `Page`, `Component` o `Service`.

**Justificación y ejemplo.** `Views/GestionInvestigacion/AreasConocimiento/AreasConocimientoPage.cshtml`, `areasConocimientoPage` y `wwwroot/js/pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js` forman una correspondencia directa.

**Excepciones.** Los partials Razor conservan el prefijo `_` y un nombre descriptivo. Los archivos JavaScript compartidos de `app`, `constants`, `infrastructure`, `utils` y `components` mantienen sus nombres actuales. Las páginas Razor que no requieren inicialización JavaScript no necesitan `data-page`.

**Impacto al aplicar.** Se actualizan las rutas de vista explícitas en controladores MVC, las referencias a vistas, las claves de `routes.js` y los imports de módulos renombrados. Las acciones y URL públicas MVC se conservan. Se comprueba la correspondencia entre vista, `data-page`, clave y módulo.

## 8. API y seguridad

**Problema que resuelve.** Las respuestas, validaciones y restricciones de acceso pueden diferir entre operaciones que cumplen una función similar.

**Convención.** Los controladores API delegan las reglas de negocio en servicios y usan `BaseApiController` para devolver los estados y cuerpos acordados con sus consumidores. Cada acción declara el verbo HTTP correspondiente. La autorización se comprueba en el servidor para cada operación según sus permisos aprobados. Los errores de aplicación se traducen mediante el manejo centralizado existente.

**Justificación y ejemplo.** `AreasConocimientoController` delega en `IAreasConocimientoService` y usa `Success`, `SuccessCreate` y `SuccessNoContent`. `ExceptionMiddleware` traduce los códigos de error de aplicación a estados HTTP.

**Excepciones.** Una respuesta o ruta existente puede diferir si su contrato lo requiere. Antes de exigir un validador automático en una acción se comprobará su registro efectivo, porque `ValidationModelFilter` continúa cuando no encuentra uno. Las reglas concretas de roles y validación se definirán después de auditar cada operación.

**Impacto al aplicar.** Revisar verbo, URL, estados de éxito y error, cuerpo, permisos y consumidores antes de cambiar un endpoint. Verificar una solicitud válida, una inválida y un acceso no autorizado según el contrato afectado.

## 9. Servicios y persistencia

**Problema que resuelve.** La distribución irregular de reglas, consultas y escrituras puede dificultar la corrección y hacer costosas las operaciones de datos.

**Convención.** El servicio coordina reglas y operaciones. El repositorio encapsula consultas y escrituras. En lecturas se eligen seguimiento, proyección, filtros, orden y paginación según el uso real. Se utiliza `IPersistenceService` donde aporta el manejo de errores o las transacciones ya previstas por el flujo.

**Justificación y ejemplo.** `AreasConocimientoService` coordina validaciones y repositorio. `AreasConocimientoRepository` proyecta consultas de lectura con `AsNoTracking` y obtiene entidades con seguimiento para actualizarlas. `PersistenceService` ofrece persistencia y transacciones.

**Excepciones.** No se exige `AsNoTracking`, proyección, transacción o `CancellationToken` en toda operación de forma indiscriminada. La elección depende del comportamiento y costo de la consulta o escritura.

**Impacto al aplicar.** Identificar consultas consumidoras, relaciones, filtros globales, índices y límites transaccionales antes de mover lógica u optimizar. Comprobar resultados y escrituras con datos de prueba, incluida una condición de fallo relevante.

## 10. Contratos y modelo

**Problema que resuelve.** Un DTO puede exponer datos innecesarios o cambiar la respuesta esperada por la interfaz cuando se modifica una entidad o consulta.

**Convención.** Agrupar solicitudes y respuestas por dominio y módulo. Nombrar los DTO según su uso. Separar lista y detalle cuando sus datos difieran. Expresar nulabilidad y colecciones de acuerdo con el contrato efectivo. Revisar controlador, servicio, repositorio y cliente antes de cambiar un DTO público.

**Justificación y ejemplo.** `AreaConocimientoCreateRequestDto` define los datos de entrada del catálogo. `PropuestaDetailResponseDto` distingue propiedades opcionales y colecciones del detalle.

**Excepciones.** Una entidad puede tener propiedades internas que no pertenezcan a la respuesta. Los módulos pequeños pueden conservar un DTO común cuando lista y detalle comparten exactamente el contrato requerido.

**Impacto al aplicar.** Contrastar nombres JSON, nulabilidad, paginación y estados HTTP con los consumidores. Los cambios de entidad, configuración, filtro o esquema requieren revisar por separado el contexto, snapshot, migraciones y datos existentes antes de autorizar su aplicación.

## 11. Razor y JavaScript

**Problema que resuelve.** La coordinación de interfaz, el acceso a la API y la manipulación del DOM pueden quedar mezclados o duplicados entre páginas.

**Convención.** Las vistas principales, sus claves `data-page` y sus módulos JavaScript siguen la nomenclatura de la sección 7. Una página coordina eventos y estado. Un servicio construye solicitudes mediante `API_ROUTES` y `apiClient`. Un componente maneja una parte concreta de la interfaz. Utilizar partials cuando separen responsabilidades claras y mantener sincronizados sus identificadores con los selectores JavaScript.

**Justificación y ejemplo.** `AreasConocimientoPage.cshtml` usa partials para filtros, lista y formulario. `areasConocimientoPage.js` coordina el servicio y los componentes del módulo. `areasConocimientoService.js` utiliza `API_ROUTES` y `apiClient`.

**Excepciones.** Una página estática puede carecer de `data-page`. Una función o fragmento usado pocas veces puede permanecer local si su comportamiento depende del módulo. Los archivos compartidos conservan sus nombres y responsabilidades existentes hasta que una revisión concreta justifique cambiarlos.

**Impacto al aplicar.** Verificar vista, clave, importación dinámica y exportación `init`. Al modificar formularios o componentes, comprobar carga, eventos, respuesta de la API, errores y recuperación del estado visual.

## 12. CSS y verificación

**Problema que resuelve.** Reglas repartidas o cargadas varias veces pueden producir estilos inconsistentes y dificultar la comprobación de cambios visuales.

**Convención.** Mantener Bootstrap y las variables CSS existentes. Ubicar reglas en `base`, `layout`, `components` o `pages` según su alcance. Cargar estilos compartidos por `site.css` y los específicos en la página que los necesita. Elegir las comprobaciones según los archivos y flujos afectados y registrar su resultado real.

**Justificación y ejemplo.** `site.css` reúne los imports de estilos compartidos y `base/variables.css` define colores y tipografías. `_LayoutBase.cshtml` carga `site.css` y permite estilos propios mediante la sección `Styles`.

**Excepciones.** Una regla específica puede permanecer en `pages` aunque se parezca a otra. No se extrae ni se cambia Bootstrap por motivos exclusivamente estéticos. Una prueba vacía no acredita el funcionamiento de un flujo.

**Impacto al aplicar.** Revisar orden y duplicación de carga, selectores, estados visuales y ancho móvil. Compilar para C# y Razor, verificar JavaScript y CSS por separado y comprobar el caso correcto y un fallo relevante cuando el comportamiento cambie. Distinguir revisión estática, prueba automatizada y comprobación manual.

## Aplicación y verificación

Este documento registra las decisiones de aquella fase. Para cambios actuales, consulta las guías vigentes y modifica cada módulo según el comportamiento comprobado; no se realizan renombramientos o movimientos masivos por el solo hecho de conservar este antecedente.

Cuando se apliquen cambios en C# o Razor, se compilará la solución y se ejecutarán las pruebas pertinentes. Los cambios de JavaScript y CSS se comprobarán por separado. Para cualquier contrato compartido se verificará al menos un caso correcto y un fallo relevante, siguiendo `AGENTS.md` y las guías de `docs/`.
