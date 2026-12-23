//  routes.js
const pages = {
  // ==========================================
  // HUBS
  // ==========================================
  pagePropuestaSimilitud: () =>
    import("../hub/pages/pagePropuestaSimilitud.js"),

  // ==========================================
  // AUTENTICACIÓN
  // ==========================================
  authPage: () => import("../pages/auth/authPage.js"),

  // ==========================================
  // DASHBOARD
  // ==========================================
  pageDashboardAcademico: () =>
    import("../pages/dashboard/dashboardAcademicoPage.js"),

  // ==========================================
  // GESTIÓN DE USUARIOS
  // ==========================================

  // Usuarios
  pageUsuario: () =>
    import("../pages/gestionUsuarios/usuarios/usuariosPage.js"),
  pageCrearUsuario: () =>
    import("../pages/gestionUsuarios/usuarios/crearUsuarioPage.js"),
  pageEditarUsuario: () =>
    import("../pages/gestionUsuarios/usuarios/editarUsuarioPage.js"),

  // Perfil de usuario
  pagePerfilUsuario: () =>
    import("../pages/gestionUsuarios/perfilUsuario/perfilUsuarioPage.js"),

  // Perfiles docentes
  pagePerfilDocente: () =>
    import("../pages/gestionUsuarios/perfilesDocentes/perfilesDocentesPage.js"),

  pageCrearPerfilDocente: () =>
    import("../pages/gestionUsuarios/perfilesDocentes/crearPerfilDocentePage.js"),

  pageEditarPerfilDocente: () =>
    import("../pages/gestionUsuarios/perfilesDocentes/editarPerfilDocentePage.js"),

  // ==========================================
  // GESTIÓN ACADÉMICA
  // ==========================================

  // Estudiantes
  pageEstudiante: () =>
    import("../pages/gestionAcademica/estudiantes/estudiantesPage.js"),

  // Propuestas
  pagePropuestas: () =>
    import("../pages/gestionAcademica/propuestas/propuestasPage.js"),
  pageCrearPropuesta: () =>
    import("../pages/gestionAcademica/propuestas/crearPropuestaPage.js"),
  pageEditarPropuesta: () =>
    import("../pages/gestionAcademica/propuestas/editarPropuestaPage.js"),

  // Ciclos académicos
  pageCicloAcademico: () =>
    import("../pages/gestionAcademica/ciclosAcademicos/ciclosAcademicosPage.js"),

  // Pilotos
  pagePilotos: () => import("../pages/gestionAcademica/pilotos/pilotosPage.js"),

  // ==========================================
  // GESTIÓN DE INVESTIGACIÓN
  // ==========================================
  pageLineasInvestigacion: () =>
    import(
      "../pages/gestionInvestigacion/lineasInvestigacion/lineasInvestigacionPage.js"
    ),
  pageAreasConocimiento: () =>
    import(
      "../pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js"
    ),

  // ==========================================
  // REVISIÓN ACADÉMICA
  // ==========================================

  // Revisores
  pageRevisor: () =>
    import("../pages/revisionAcademica/revisores/revisoresPage.js"),

  // Asignaciones
  pageAsignacion: () =>
    import("../pages/revisionAcademica/asignaciones/asignacionesPage.js"),
  pageAsignarRevisor: () =>
    import("../pages/revisionAcademica/asignaciones/asignarRevisorPage.js"),

  // Seguimiento
  pageSeguimiento: () =>
    import("../pages/revisionAcademica/seguimiento/seguimientoPage.js"),

  // Revisiones
  pageRevisiones: () =>
    import("../pages/revisionAcademica/revisiones/revisionesPage.js"),
  pageRevisionesDetalle: () =>
    import("../pages/revisionAcademica/revisiones/detalle/revisionDetallePage.js"),

  // ==========================================
  // HERRAMIENTAS
  // ==========================================

  // Propuestas históricas
  pagePropuestasHistoricas: () =>
    import("../pages/herramientas/propuestasHistoricas/propuestasHistoricasPage.js"),
};

const publicPages = [
  "pageLogin",
  "pageNotFound",
  "pageError",
  "pageAccessDenied",
];

export { pages, publicPages };
