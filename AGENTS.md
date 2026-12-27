# Guía de trabajo de AGPTUG

Aplica estas instrucciones desde la raíz de la solución .NET 10. Antes de editar, lee la guía correspondiente al comportamiento que vas a cambiar. En `AGPTUG.Web` conviven ambas partes. Consulta el [índice de documentación](docs/README.md) para localizar las demás guías.

| Trabajo | Guía |
| --- | --- |
| MVC de vistas, Razor, navegación, estilos, JavaScript y consumo de la API | [Frontend](docs/frontend.md) |
| API, autorización, servicios, contratos, persistencia, integraciones y pruebas | [Backend](docs/backend.md) |
| Módulo completo, cambios de ruta, permisos, datos enviados o respuestas | Ambas |

## Antes de cambiar código

1. Revisa `git status --short` y conserva el trabajo existente. Identifica el módulo, sus consumidores y el resultado esperado.
2. Sigue una operación equivalente de principio a fin. Para un catálogo pequeño usa Áreas de Conocimiento en Gestión de Investigación. Para formularios separados y relaciones revisa Perfil Docente en Gestión de Usuarios.
3. Conserva el estilo local, los nombres de dominio en español y los nombres técnicos existentes. Usa UTF-8 y textos de interfaz en español. Respeta mayúsculas y plurales de rutas, archivos e importaciones.
4. Limita el cambio al flujo solicitado. Reutiliza componentes, servicios y contratos antes de añadir dependencias. Evita reformatear módulos ajenos, modificar bibliotecas de terceros o editar salidas de compilación.

## Slice lógico de un módulo

Para un dominio `X` como `GestionAcademica`, busca en estas cinco ubicaciones según la responsabilidad del archivo.

| Responsabilidad | Ruta |
| --- | --- |
| Models/X | `src/AGPTUG.Models/X` |
| Data/Repositories/X | `src/AGPTUG.Data/Repositories/X` |
| Business/Services/X | `src/AGPTUG.Business/Services/X` |
| Business/Validations/X | `src/AGPTUG.Business/Validations/X` |
| Web/Views/X | `src/AGPTUG.Web/Views/X` |

Para cambios de punta a punta, sigue siempre este orden al leer y editar: **Models → Data → Business → Web → Tests**. En Web revisa también los controladores, validadores de entrada y consumidores JavaScript. Conserva las ubicaciones existentes de los flujos transversales.

## Contrato entre frontend y backend

Para cambios compartidos, compara la acción HTTP y sus DTO con `wwwroot/js/constants/apiRoutes.js`, el servicio JavaScript y la página que lee la respuesta. Verifica verbo, URL, ubicación del identificador, nombres JSON, nulabilidad, paginación y estados HTTP. Comprueba los permisos en el servidor incluso si la interfaz oculta la acción.

Por ejemplo, en Áreas de Conocimiento la vista se sirve desde `AreaConocimientoController` y la API desde `AreasConocimientoController`. Conserva esa diferencia al modificar enlaces y peticiones.

## Verificación y entrega

- Para cambios en C# o Razor, ejecuta `dotnet build AGPTUG.slnx` desde la raíz. Verifica por separado los cambios en JavaScript, CSS y Python.
- Ejecuta `dotnet test tests/AGPTUG.Tests/AGPTUG.Tests.csproj` para los cambios cubiertos por .NET. Ejecuta también las pruebas de integración o JavaScript que correspondan según la [guía de pruebas](docs/pruebas.md). Una prueba vacía no demuestra que el flujo funcione.
- Comprueba el caso correcto y al menos un fallo relevante según la guía. Usa datos de prueba. Mantén credenciales, conexiones privadas y datos personales fuera de los cambios y de los informes.
- Resume el comportamiento modificado, las comprobaciones ejecutadas y cualquier limitación. Distingue una revisión estática de una prueba ejecutada.
- Actualiza la guía correspondiente cuando cambien contratos, flujos o comandos documentados.
