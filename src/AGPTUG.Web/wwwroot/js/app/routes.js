//  routes.js
const pages = {
  // ==========================================
  // HUBS
  // ==========================================
  similitudPage: () =>
    import("../pages/herramientas/similitud/similitudPage.js"),

  // ==========================================
  // AUTENTICACIÓN
  // ==========================================
  authPage: () => import("../pages/auth/authPage.js"),

  // ==========================================
  // DASHBOARD
  // ==========================================
  dashboardPage: () =>
    import("../pages/dashboard/dashboardPage.js"),

  // ==========================================
  // GESTIÓN DE USUARIOS
  // ==========================================

  // Usuarios
  usuariosPage: () =>
    import("../pages/gestionUsuarios/usuarios/usuariosPage.js"),
  crearUsuarioPage: () =>
    import("../pages/gestionUsuarios/usuarios/crearUsuarioPage.js"),
  editarUsuarioPage: () =>
    import("../pages/gestionUsuarios/usuarios/editarUsuarioPage.js"),

  // Perfil de usuario
  perfilUsuarioPage: () =>
    import("../pages/gestionUsuarios/perfilUsuario/perfilUsuarioPage.js"),

  // Perfiles docentes
  perfilesDocentesPage: () =>
    import("../pages/gestionUsuarios/perfilesDocentes/perfilesDocentesPage.js"),

  crearPerfilDocentePage: () =>
    import("../pages/gestionUsuarios/perfilesDocentes/crearPerfilDocentePage.js"),

  editarPerfilDocentePage: () =>
    import("../pages/gestionUsuarios/perfilesDocentes/editarPerfilDocentePage.js"),

  // ==========================================
  // GESTIÓN ACADÉMICA
  // ==========================================

  // Estudiantes
  estudiantesPage: () =>
    import("../pages/gestionAcademica/estudiantes/estudiantesPage.js"),

  // Propuestas
  propuestasPage: () =>
    import("../pages/gestionAcademica/propuestas/propuestasPage.js"),
  crearPropuestaPage: () =>
    import("../pages/gestionAcademica/propuestas/crearPropuestaPage.js"),
  detallePropuestaPage: () =>
    import("../pages/gestionAcademica/propuestas/detallePropuestaPage.js"),
  editarPropuestaPage: () =>
    import("../pages/gestionAcademica/propuestas/editarPropuestaPage.js"),

  // Ciclos académicos
  ciclosAcademicosPage: () =>
    import("../pages/gestionAcademica/ciclosAcademicos/ciclosAcademicosPage.js"),

  // Pilotos
  pilotosPage: () => import("../pages/gestionAcademica/pilotos/pilotosPage.js"),

  // ==========================================
  // GESTIÓN DE INVESTIGACIÓN
  // ==========================================
  lineasInvestigacionPage: () =>
    import(
      "../pages/gestionInvestigacion/lineasInvestigacion/lineasInvestigacionPage.js"
    ),
  areasConocimientoPage: () =>
    import(
      "../pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js"
    ),

  // ==========================================
  // REVISIÓN ACADÉMICA
  // ==========================================

  // Revisores
  revisoresPage: () =>
    import("../pages/revisionAcademica/revisores/revisoresPage.js"),

  // Asignaciones
  asignacionesPage: () =>
    import("../pages/revisionAcademica/asignaciones/asignacionesPage.js"),
  asignarRevisorPage: () =>
    import("../pages/revisionAcademica/asignaciones/asignarRevisorPage.js"),

  // Seguimiento
  seguimientoPage: () =>
    import("../pages/revisionAcademica/seguimiento/seguimientoPage.js"),

  // Revisiones
  revisionesPage: () =>
    import("../pages/revisionAcademica/revisiones/revisionesPage.js"),
  revisionesDetallePage: () =>
    import("../pages/revisionAcademica/revisiones/detalle/revisionesDetallePage.js"),

  // ==========================================
  // HERRAMIENTAS
  // ==========================================

  // Propuestas históricas
  propuestasHistoricasPage: () =>
    import("../pages/herramientas/propuestasHistoricas/propuestasHistoricasPage.js"),
};

const publicPages = [
  "authPage",
  "notFoundPage",
  "errorPage",
  "accessDeniedPage",
];

export { pages, publicPages };
