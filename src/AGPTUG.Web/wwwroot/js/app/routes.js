const pages = {
  // ==========================================
  // HUBS
  // ==========================================
  pagePropuestaSimilitud: () =>
    import("../hub/pages/pagePropuestaSimilitud.js"),

  // ==========================================
  // AUTENTICACIÓN
  // ==========================================
  pageLogin: () => import("../pages/auth/login/loginPage.js"),

  // ==========================================
  // DASHBOARD
  // ==========================================
  pageDashboardAcademico: () =>
    import("../pages/dashboard/dashboardAcademicoPage.js"),

  // ==========================================
  // GESTIÓN ACADÉMICA
  // ==========================================

  // Usuarios
  pageUsuario: () =>
    import("../pages/gestionAcademica/usuarios/usuariosPage.js"),
  pageCrearUsuario: () =>
    import("../pages/gestionAcademica/usuarios/crearUsuarioPage.js"),
  pageEditarUsuario: () =>
    import("../pages/gestionAcademica/usuarios/editarUsuarioPage.js"),

  // Roles
  pageRol: () => import("../pages/rol/rolesPage.js"),

  // Estudiantes
  pageEstudiante: () =>
    import("../pages/gestionAcademica/estudiantes/estudiantesPage.js"),

  // Propuestas
  pagePropuesta: () =>
    import("../pages/gestionAcademica/propuestas/propuestasPage.js"),
  pageCrearPropuesta: () =>
    import("../pages/gestionAcademica/propuestas/crearPropuestaPage.js"),

  // Ciclos académicos
  pageCicloAcademico: () =>
    import("../pages/gestionAcademica/ciclosAcademicos/ciclosAcademicosPage.js"),

  // Pilotos
  pagePilotos: () => import("../pages/gestionAcademica/pilotos/pilotosPage.js"),

  // ==========================================
  // REVISIÓN ACADÉMICA
  // ==========================================

  // Revisores
  pageRevisor: () =>
    import("../pages/revisionAcademica/revisores/revisoresPage.js"),

  // Asignaciones
  pageAsignacion: () =>
    import("../pages/revisionAcademica/asignaciones/asignacionesPage.js"),

  // Seguimiento
  pageSeguimiento: () =>
    import("../pages/revisionAcademica/seguimiento/seguimientoPage.js"),

  // Revisiones
  pageRevisiones: () => import("../pages/revisiones/revisionesPage.js"),
  pageRevisionesDetalle: () =>
    import("../pages/revisiones/detalle/revisionDetallePage.js"),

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
