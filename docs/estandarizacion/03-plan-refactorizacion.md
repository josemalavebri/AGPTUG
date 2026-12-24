# Plan de refactorización de AGPTUG

## Estado y alcance

Proyecto 01, fase 03. Orden y alcance aprobados. Las unidades se ejecutarán por separado después de presentar su diagnóstico, solución, archivos, riesgos y verificaciones concretas. Aprobar este plan no autoriza cambios masivos, reglas de negocio nuevas ni modificaciones de base de datos.

El plan se basa en el reconocimiento inicial y en los estándares aprobados de `02-estandares.md`. La auditoría detallada sigue abierta. Las soluciones de cada unidad se precisarán con evidencia antes de modificar código.

## Orden de trabajo

| Unidad | Problema y resultado buscado | Componentes principales | Dependencias | Prioridad | Riesgo | Verificación necesaria | Estado |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1. Validación de solicitudes | Determinar qué entradas llegan sin rechazo efectivo y proponer una corrección acotada del registro, filtro y respuesta | `WebDependencyInjection.cs`, `ValidationModelFilter.cs`, DTO, validadores y middleware | Inventario de las solicitudes y sus reglas existentes | Alta | Alto, puede cambiar respuestas de múltiples API | Casos válidos, incompletos e inválidos; HTTP, cuerpo y ausencia de escritura | Implementado; verificación parcial |
| 2. Autorización | Comparar permisos previstos y efectivos en API y SignalR y corregir solo accesos confirmados | Controladores API, políticas, servicios de autorización, `PropuestasHistoricasHub.cs` | Matriz de permisos aprobada por operación | Alta | Alto, puede bloquear usuarios o dejar accesos abiertos | Identidades de prueba permitidas, denegadas y anónimas | Pendiente |
| 3. Persistencia compartida | Revisar filtros, transacciones, traducción de errores y uso del servicio de persistencia | `AGPTUGDbContext.cs`, `PersistenceService.cs`, configuraciones y repositorios consumidores | Análisis de consultas y efectos sobre ambos contextos | Alta | Alto, afecta integridad y consultas | Lecturas, escrituras y fallos con base de prueba | Pendiente |
| 4. Contratos API y JavaScript | Alinear los extremos de cada ruta usada sin cambiar contratos públicos inadvertidamente | `apiRoutes.js`, servicios JavaScript, controladores y DTO afectados | Unidades 1 y 2 cuando haya validación o permisos | Alta | Medio | Verbo, URL, identificador, datos, estados y errores con datos de prueba | Pendiente |
| 5. Backend por dominio | Corregir problemas demostrados de consultas, responsabilidades o duplicación, un módulo cada vez | Servicios, repositorios, DTO y configuraciones del módulo | Unidad 3 y contratos del módulo | Media | Medio a alto | Resultado correcto, fallo relevante y persistencia según operación | Pendiente |
| 6. Razor y JavaScript por módulo | Comprobar formularios, eventos, componentes y páginas renombradas | Vistas `*Page.cshtml`, `routes.js`, módulos `*Page.js`, componentes y servicios | Unidad 4 en los flujos que consumen API | Media | Medio | Carga, navegación, eventos, operación correcta y recuperación tras fallo en navegador | Pendiente |
| 7. CSS | Consolidar solo duplicaciones o problemas de carga y presentación confirmados | `site.css`, layouts, `base`, `components` y `pages` | Identificar las vistas de la unidad 6 | Media | Medio | Comparación visual en escritorio y móvil de páginas afectadas | Pendiente |
| 8. Verificación de cada conjunto | Registrar qué se implementó y qué se comprobó efectivamente | Archivos intervenidos y registro de progreso | Cada unidad correspondiente | Alta | Variable | Compilación, pruebas útiles y comprobaciones específicas del flujo | Pendiente |

## Secuencia de módulos para la unidad 5

Comenzar por Áreas de Conocimiento para contrastar un catálogo pequeño. Continuar con Gestión de Usuarios y Auth, Gestión Académica, Revisión Académica, Dashboard y Herramientas. En cada módulo se identificarán los consumidores de la API y el comportamiento esperado antes de proponer cambios.

## Unidad 1 — Diagnóstico y propuesta para revisión

**Estado actual verificado en código.** `BaseApiController` aplica `ValidationModelFilter` a las acciones API. `WebDependencyInjection.AddWebMvc` establece `SuppressModelStateInvalidFilter = true`. El filtro solo busca `IValidator<T>` en el contenedor y continúa si no lo encuentra, sin revisar `ModelState`. El registro de validadores FluentValidation en `AddWebValidation` está comentado y `ValidatorUsuarioCreateRequest.cs` permanece íntegramente dentro de un comentario de bloque. Se encontraron 28 archivos `*RequestDto.cs`, 19 con anotaciones de validación y 9 sin esas anotaciones. Este recuento no demuestra que las reglas de los nueve restantes estén ausentes de otras capas.

**Problema.** Los errores que produce la validación de modelos anotados no tienen una respuesta automática y no son tratados por el filtro actual. `ValidationWebException` y `ExceptionMiddleware` ya ofrecen la traducción de un error de validación a HTTP 400, pero el filtro solo alcanza esa ruta cuando encuentra un `IValidator<T>` registrado. Los validadores de negocio son independientes y su cobertura varía por módulo.

**Corrección aplicada.** Al comienzo de `ValidationModelFilter` se comprueba `ModelState`. Si contiene errores, se lanza la excepción de validación existente con un mensaje general en español. El mensaje evita exponer detalles del analizador JSON y conserva el sobre de error de la API. La búsqueda de `IValidator<T>` permanece para futuros validadores registrados. No se activó el validador comentado ni se añadieron anotaciones o reglas a DTO existentes, porque esas decisiones necesitan revisar los contratos y reglas de cada módulo.

**Archivos a intervenir.** Principalmente `src/AGPTUG.Web/Infrastructure/Filters/ValidationModelFilter.cs`. Revisar `WebDependencyInjection.cs`, `ValidationWebException.cs`, `ExceptionMiddleware.cs` y `ApiResponseWriterMapper.cs` como consumidores del recorrido. Modificarlos solo si la verificación muestra una necesidad concreta.

**Dependencias y riesgo.** La respuesta de solicitudes inválidas anotadas cambiaría a HTTP 400 antes de ejecutar la acción. Puede afectar clientes que hoy reciben otra respuesta para esos datos. Los DTO sin anotaciones y los validadores de negocio vacíos permanecen como pendientes por módulo. Se comprobará que la respuesta no exponga detalles internos de excepciones.

**Verificación requerida.** Compilar la solución. En un entorno de prueba, enviar una solicitud válida y otra con `Nombre` vacío a un endpoint que use un DTO con `[Required]`, como la creación de Áreas de Conocimiento. Comprobar HTTP, cuerpo y ausencia de escritura en el caso inválido. Probar además JSON mal formado y una solicitud válida de un DTO sin anotaciones para detectar regresiones de enlace de modelo. Ejecutar las pruebas .NET existentes, dejando constancia de que la prueba actual está vacía y no acredita el flujo.

**Verificación ejecutada.** `dotnet build AGPTUG.slnx --no-restore -v quiet` finalizó con cero errores y nueve advertencias de dependencias ya existentes. `dotnet test tests/AGPTUG.Tests/AGPTUG.Tests.csproj --no-restore -v quiet` aprobó la única prueba vacía al ejecutarse fuera del sandbox; la primera ejecución aislada se anuló porque `vstest` no conectó con `testhost`. Con la API iniciada localmente, `POST /api/Auth` con `{}` y con JSON mal formado devolvió HTTP 400 y `error.code = Validation`, con el mensaje general en español. `GET /api/AreasConocimiento` anónimo devolvió HTTP 401. La API local se detuvo al terminar.

**Pendiente para verificar completamente.** No se ejecutó una solicitud válida con datos de prueba ni una operación autenticada contra la base de datos. Tampoco se comprobó persistencia, porque las solicitudes inválidas a Auth se rechazaron antes de llegar a esa capa. Esta unidad permanece en estado de verificación parcial.

## Límites y pendientes conocidos

- Las reglas de negocio aún no definidas de Tipos de Trabajo de Titulación quedan fuera de la primera ejecución. La actualización que devuelve éxito cuando el repositorio informa que no modificó un registro se documentará para decidir su corrección cuando se aborde ese módulo.
- No se incorporarán pruebas nuevas de módulos en esta primera ejecución, según la decisión previa del responsable. La prueba vacía existente no cuenta como verificación funcional. Se propondrán comprobaciones ejecutables para cada cambio.
- La referencia de `TesisController` a `Views/General/Tesis/Index.cshtml` se revisará como defecto independiente. La vista no se encontró durante el reconocimiento.
- Ningún cambio de entidad, configuración, migración o base de datos se ejecutará sin analizar su impacto y autorizar la unidad correspondiente.
- Se conservarán los cambios locales existentes. Las migraciones históricas no se modificarán como parte de una normalización de nombres.

## Criterio de inicio de cada unidad

Antes de editar, presentar evidencia del problema, solución propuesta, lista de archivos, dependencias, riesgo y caso correcto y fallido que se verificará. Registrar por separado los estados pendiente, implementado y verificado. Un resultado de compilación o una prueba vacía no demuestra que el flujo funcione.
