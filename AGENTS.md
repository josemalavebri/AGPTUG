# Guía de trabajo de AGPTUG

## Uso eficiente del contexto y formato de respuesta

- Prioriza el ahorro de tokens. Antes de responder, revisa solo la documentación y los archivos relevantes dentro de `docs/`; usa primero los archivos del proyecto como fuente de verdad y no repitas contenido ya documentado.
- Si falta información, indica exactamente qué archivo o dato necesitas. Resume el contexto en pocas líneas antes de proponer cambios; en tareas simples, responde directamente con la solución.
- No muestres archivos completos: usa fragmentos y diffs mínimos. No expliques conceptos básicos salvo que se solicite.
- En cambios de código, modifica solo lo necesario y menciona los archivos afectados. Pregunta primero si la tarea es ambigua o puede causar cambios importantes.
- Estructura la respuesta como: **Diagnóstico breve**, **Acción realizada o código necesario**, **Archivos modificados** y **Verificación mínima**.

## Pruebas y consumo de tokens

- No ejecutes la suite completa por defecto. Ejecuta solo las pruebas relacionadas con los archivos modificados y prioriza las unitarias rápidas.
- Ejecuta pruebas de integración o end-to-end únicamente cuando sean necesarias. Antes de ejecutar pruebas costosas, solicita confirmación.
- Muestra solo errores, fallos y un resumen breve. No repitas pruebas que ya pasaron sin cambios relevantes.
- Si detectas pruebas duplicadas, lentas o irrelevantes, repórtalas en lugar de ejecutarlas todas.

Aplica estas instrucciones desde la raíz de la solución .NET 10. Antes de editar, lee la guía correspondiente al comportamiento que vas a cambiar. En `AGPTUG.Web` conviven ambas partes. Consulta el [índice de documentación](docs/README.md) para localizar las demás guías. Antes de decidir si un cambio requiere documentación y dónde registrarlo, lee la [guía de documentación](docs/como-hacer/mantener-documentacion.md).

| Trabajo | Guía |
| --- | --- |
| MVC de vistas, Razor, navegación, estilos, JavaScript y consumo de la API | [Frontend](docs/como-hacer/cambiar-frontend.md). Antes de crear o modificar HTML o Razor, revisa la [guía visual](docs/referencia/guia-visual.html) y aplica sus patrones de jerarquía, superficies, contraste y componentes. |
| API, servicios, validaciones de negocio y persistencia | [Backend](docs/como-hacer/cambiar-backend.md) |
| Módulo completo o cambios compartidos entre la API y la interfaz | [Frontend](docs/como-hacer/cambiar-frontend.md) y [Backend](docs/como-hacer/cambiar-backend.md) |
| Rutas, DTO, respuestas o permisos | [Revisar un contrato HTTP](docs/como-hacer/revisar-contrato-http.md) y las guías de las capas afectadas |
| Arranque local y migraciones | [Primer arranque](docs/tutoriales/primer-arranque.md) y [base local](docs/como-hacer/preparar-base-local.md) |
| Similitud, documentos y propuestas históricas | [Integraciones](docs/como-hacer/trabajar-con-integraciones.md) |
| Selección y ejecución de comprobaciones | [Pruebas](docs/como-hacer/verificar-cambios.md) |
| Decidir si un cambio se documenta y en qué archivo | [Guía de documentación](docs/como-hacer/mantener-documentacion.md) |

## Antes de cambiar código

1. Revisa `git status --short` y conserva el trabajo existente. Identifica el módulo, sus consumidores y el resultado esperado.
2. Sigue una operación equivalente de principio a fin. Para un catálogo pequeño usa Áreas de Conocimiento en Gestión de Investigación. Para formularios separados y relaciones revisa Perfil Docente en Gestión de Usuarios.
3. Conserva el estilo local, los nombres de dominio en español y los nombres técnicos existentes. Usa UTF-8 y textos de interfaz en español. Respeta mayúsculas y plurales de rutas, archivos e importaciones.
4. Limita el cambio al flujo solicitado. Reutiliza componentes, servicios y contratos antes de añadir dependencias. Evita reformatear módulos ajenos, modificar bibliotecas de terceros o editar salidas de compilación.
5. Centraliza las directivas `using` compartidas de C# en el archivo de `global using` del proyecto.

## Slice lógico de un módulo

Identifica el dominio en el [mapa de módulos](docs/referencia/modulos.md) y consulta [Arquitectura](docs/explicacion/arquitectura.md) para seguir la operación entre proyectos. Para un dominio `X` como `GestionAcademica`, empieza por estas cinco ubicaciones.

| Responsabilidad | Ruta |
| --- | --- |
| Models/X | `src/AGPTUG.Models/X` |
| Data/Repositories/X | `src/AGPTUG.Data/Repositories/X` |
| Business/Services/X | `src/AGPTUG.Business/Services/X` |
| Business/Validations/X | `src/AGPTUG.Business/Validations/X` |
| Web/Views/X | `src/AGPTUG.Web/Views/X` |

Para cambios de punta a punta, sigue el orden **Models → Data → Business → Web → Tests** al leer y editar. En Web revisa también los controladores, validadores de entrada y consumidores JavaScript. Conserva las ubicaciones existentes de los flujos transversales.

En escrituras, Web valida la entrada HTTP, Business aplica las reglas de dominio y Data se encarga de las consultas y la persistencia. Documenta los cambios según los criterios de la guía de documentación: las guías técnicas recogen patrones compartidos y las reglas particulares permanecen junto al código y sus pruebas, salvo que necesiten una guía funcional del módulo. Usa la sección de EF Core y SQL Server para mapeos, consultas y cambios de esquema.

## Contrato entre frontend y backend

Para cambios compartidos, compara la acción HTTP y sus DTO con `wwwroot/js/constants/apiRoutes.js`, el servicio JavaScript y la página que lee la respuesta. Verifica verbo, URL, ubicación del identificador, nombres JSON, nulabilidad, paginación, estados HTTP y cuerpos de éxito y error. Comprueba los permisos y el alcance sobre el recurso en el servidor, incluido el acceso directo cuando corresponda.

Por ejemplo, en Áreas de Conocimiento la vista se sirve desde `AreaConocimientoController` y la API desde `AreasConocimientoController`. Conserva esa diferencia al modificar enlaces y peticiones.

## Verificación y entrega

- Registra en [BACKLOG.md](BACKLOG.md) todas las recomendaciones y acciones pendientes para el proyecto, incluidas las mejoras fuera del alcance actual y las verificaciones no realizadas. No las dejes solo en la respuesta ni dupliques entradas: actualiza la existente si corresponde. Indica la acción concreta y el criterio de cierre. El backlog no sustituye la ejecución de lo que ya esté autorizado y dentro del alcance.
- Para cambios en C# o Razor, ejecuta `dotnet build AGPTUG.slnx` desde la raíz. Verifica por separado los cambios en JavaScript, CSS y Python.
- Para los cambios cubiertos por .NET, ejecuta las pruebas relacionadas de `tests/AGPTUG.Tests/AGPTUG.Tests.csproj` con un filtro adecuado. Usa la [guía de pruebas](docs/como-hacer/verificar-cambios.md) para elegir las pruebas HTTP, de persistencia y de JavaScript que correspondan. Para integración de persistencia, usa SQL Server o LocalDB con una base aislada de pruebas.
- Para cambios de Razor, estilos o navegación, comprueba también el flujo en navegador. Para cambios en Python, ejecuta el flujo afectado con una entrada conocida.
- Comprueba el caso correcto y al menos un fallo relevante según la guía. Usa datos de prueba. Mantén credenciales, conexiones privadas y datos personales fuera de los cambios y de los informes.
- Resume el comportamiento modificado, las comprobaciones ejecutadas y cualquier limitación. Distingue una revisión estática de una prueba ejecutada.
- Revisa la guía de documentación antes de actualizar archivos de `docs/`. Actualiza únicamente la documentación cuyo propósito corresponda al cambio.
