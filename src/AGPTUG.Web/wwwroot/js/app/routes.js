const pages = {
  // Auth
  pageLogin: () => import("../pages/auth/login/pageLogin.js"),
  pageUsuario: () => import("../pages/usuario/usuariosPage.js"),
  pageRol: () => import("../pages/rol/rolesPage.js"),
  pageEstudiante: () => import("../pages/estudiante/estudiantesPage.js"),
  pagePropuesta: () => import("../pages/propuesta/propuestasPage.js"),
  pageAsignacion: () => import("../pages/asignacion/asignacionesPage.js"),
  pageCicloAcademico: () => import("../pages/ciclosAcademicos/ciclosAcademicosPage.js"),
};

const publicPages = [
  "pageLogin",
  "pageNotFound",
  "pageError",
  "pageAccessDenied",
];

export { pages, publicPages };
