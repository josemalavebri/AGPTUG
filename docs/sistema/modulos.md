# Mapa de módulos

La columna de ubicación identifica el dominio principal para buscar vistas, controladores, DTO, servicios y repositorios. Las operaciones transversales pueden aparecer en otros dominios.

| Dominio | Flujos y entradas |
| --- | --- |
| `GestionAcademica` | Ciclos, estudiantes, pilotos, propuestas y versiones. Empieza por los controladores de Propuestas o VersionesPropuesta para seguir los cambios de propuestas. |
| `GestionInvestigacion` | Áreas de conocimiento, líneas y sublíneas. Áreas de Conocimiento es la referencia para catálogos. Los tipos de trabajo de titulación son datos fijos usados por Perfil Docente. |
| `GestionUsuarios` | Usuarios, roles y perfiles. Consulta los [permisos de gestión de usuarios](../modulos/gestion-usuarios.md). Perfil Docente sirve de referencia para formularios separados y relaciones. |
| `RevisionAcademica` | Asignaciones, revisores, revisiones, observaciones y seguimiento. Sigue la versión de la propuesta al revisar relaciones entre operaciones. |
| `Auth` | Acceso, sesión y cierre de sesión. El controlador API de Auth está en `Controllers/Api/GestionAcademica` y la vista en `Controllers/View/Auth`. |
| `Dashboard` | Vista de panel y API DashboardAcademico. |
| `Herramientas` | Propuestas históricas y similitud. Combina Web, el contexto histórico y el servicio Python. |

Usa las cinco rutas del **slice lógico** en [AGENTS.md](../../AGENTS.md) para localizar un cambio y las guías de [Frontend](../guias/frontend.md) y [Backend](../guias/backend.md) para seguirlo de punta a punta.

Los criterios de «Más reciente» de cada listado se detallan en [Ordenamiento de listados](../modulos/ordenamiento-listados.md).
