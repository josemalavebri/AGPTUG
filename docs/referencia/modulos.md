# Mapa de módulos

Cada fila enlaza entradas representativas, no un inventario de endpoints.

| Dominio | Flujos | Entradas |
| --- | --- | --- |
| GestionAcademica | Ciclos, estudiantes, pilotos, propuestas y versiones | [MVC de propuestas](../../src/AGPTUG.Web/Controllers/View/GestionAcademica/PropuestaController.cs) · [API de propuestas](../../src/AGPTUG.Web/Controllers/Api/GestionAcademica/PropuestasController.cs) · [API de versiones](../../src/AGPTUG.Web/Controllers/Api/GestionAcademica/VersionesPropuestaController.cs) |
| GestionInvestigacion | Áreas, líneas y sublíneas | [MVC de áreas](../../src/AGPTUG.Web/Controllers/View/GestionInvestigacion/AreaConocimientoController.cs) · [API de áreas](../../src/AGPTUG.Web/Controllers/Api/GestionInvestigacion/AreasConocimientoController.cs) · [API de líneas](../../src/AGPTUG.Web/Controllers/Api/GestionInvestigacion/LineasInvestigacionController.cs) |
| GestionUsuarios | Usuarios, roles y perfiles | [MVC de usuarios](../../src/AGPTUG.Web/Controllers/View/GestionUsuarios/UsuarioController.cs) · [API de Perfil Docente](../../src/AGPTUG.Web/Controllers/Api/GestionUsuarios/PerfilDocenteController.cs) · [Permisos](gestion-usuarios.md) |
| RevisionAcademica | Asignaciones, revisores, revisiones, observaciones y seguimiento | [API de asignaciones](../../src/AGPTUG.Web/Controllers/Api/RevisionAcademica/AsignacionesController.cs) · [API de revisiones](../../src/AGPTUG.Web/Controllers/Api/RevisionAcademica/RevisionesController.cs) · [API de seguimiento](../../src/AGPTUG.Web/Controllers/Api/RevisionAcademica/SeguimientosController.cs) |
| Auth | Acceso, sesión y cierre de sesión | [MVC de acceso](../../src/AGPTUG.Web/Controllers/View/Auth/AuthController.cs) · [API de autenticación](../../src/AGPTUG.Web/Controllers/Api/GestionAcademica/AuthController.cs) |
| Dashboard | Panel académico | [MVC de panel](../../src/AGPTUG.Web/Controllers/View/Dashboard/DashboardController.cs) · [API de panel](../../src/AGPTUG.Web/Controllers/Api/Dashboard/DashboardAcademicoController.cs) |
| Herramientas | Propuestas históricas y similitud | [API de Históricas](../../src/AGPTUG.Web/Controllers/Api/Herramientas/PropuestasHistoricasController.cs) · [MVC de similitud](../../src/AGPTUG.Web/Controllers/View/Herramientas/Similitud/SimilitudController.cs) · [Integraciones](../como-hacer/trabajar-con-integraciones.md) |

Usa las cinco rutas del **slice lógico** en [AGENTS.md](../../AGENTS.md) para localizar un cambio y las guías de [Frontend](../como-hacer/cambiar-frontend.md) y [Backend](../como-hacer/cambiar-backend.md) para seguirlo de punta a punta.

Los criterios de «Más reciente» de cada listado se detallan en [Ordenamiento de listados](ordenamiento-listados.md).

Consulta los actores y condiciones en el [flujo de propuestas y revisión](flujo-de-propuestas.md).
