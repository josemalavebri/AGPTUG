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
  // GESTIÓN ACADÉMICA
  // ==========================================

  // Usuarios
  pageUsuario: () =>
    import("../pages/gestionAcademica/usuarios/usuariosPage.js"),
  pageCrearUsuario: () =>
    import("../pages/gestionAcademica/usuarios/crearUsuarioPage.js"),
  pageEditarUsuario: () =>
    import("../pages/gestionAcademica/usuarios/editarUsuarioPage.js"),

  // Perfil de usuario
  pagePerfilUsuario: () =>
    import("../pages/gestionAcademica/perfilUsuario/perfilUsuarioPage.js"),

  // Perfiles docentes
  pagePerfilDocente: () =>
    import("../pages/gestionAcademica/perfilesDocentes/perfilesDocentesPage.js"),

  pageCrearPerfilDocente: () =>
    import("../pages/gestionAcademica/perfilesDocentes/crearPerfilDocentePage.js"),

  pageEditarPerfilDocente: () =>
    import("../pages/gestionAcademica/perfilesDocentes/editarPerfilDocentePage.js"),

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
