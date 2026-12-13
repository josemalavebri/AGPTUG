const pages = {
  pagePropuestaSimilitud: () => import("../hub/pages/pagePropuestaSimilitud.js"),
  pageLogin: () => import("../pages/auth/login/pageLogin.js"),
  pageUsuario: () => import("../pages/usuario/usuariosPage.js"),
  pageCrearUsuario: () => import("../pages/usuario/crearUsuarioPage.js"),
  pageEditarUsuario: () => import("../pages/usuario/editarUsuarioPage.js"),
  pageRol: () => import("../pages/rol/rolesPage.js"),
  pageEstudiante: () => import("../pages/estudiante/estudiantesPage.js"),
  pagePropuesta: () => import("../pages/propuesta/propuestasPage.js"),
  pageCrearPropuesta: () => import("../pages/propuesta/crearPropuestaPage.js"),
  pageAsignacion: () => import("../pages/asignacion/asignacionesPage.js"),
  pageCicloAcademico: () =>
    import("../pages/ciclosAcademicos/ciclosAcademicosPage.js"),
  pageDashboardAcademico: () =>
    import("../pages/dashboard/dashboardAcademicoPage.js"),
  pageSeguimiento: () => import("../pages/seguimiento/seguimientoPage.js"),
  pageRevisor: () => import("../pages/revisor/revisoresPage.js"),
  pagePilotos: () => import("../pages/piloto/pilotosPage.js"),
  pageRevisiones: () => import("../pages/revision/revisionesPage.js"),
  pagePropuestasHistoricas: () =>
    import("../pages/propuestasHistoricas/propuestasHistoricasPage.js"),
  pageRevisionesDetalle: () =>
    import("../pages/revision/detalle/revisionesDetallePage.js"),
};

const publicPages = [
  "pageLogin",
  "pageNotFound",
  "pageError",
  "pageAccessDenied",
];

export { pages, publicPages };
