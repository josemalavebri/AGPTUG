export const API_ROUTES = {
  auth: {
    login: "/auth",
    logout: "/auth/logout",
  },
  usuario: {
    getAll: "/usuarios",
    getById: (id) => `/usuarios/${id}`,
    create: "/usuarios",
    update: (id) => `/usuarios/${id}`,
    delete: (id) => `/usuarios/${id}`,
  },
  rol: {
    getAll: "/roles",
    getById: (id) => `/rol/${id}`,
    create: "/rol",
    update: (id) => `/rol/${id}`,
    delete: (id) => `/rol/${id}`,
  },
  estudiante: {
    getAll: "/Estudiantes",
    getById: (id) => `/Estudiantes/${id}`,
    create: "/Estudiantes",
    update: (id) => `/Estudiantes/${id}`,
    delete: (id) => `/Estudiantes/${id}`,
  },
  propuesta: {
    getAll: "/Propuestas",
    getById: (id) => `/Propuestas/${id}`,
    create: "/Propuestas",
    update: (id) => `/Propuestas/${id}`,
    delete: (id) => `/Propuestas/${id}`,
  },
  asignacion: {
    getAll: "/Asignaciones",
    getById: (id) => `/Asignaciones/${id}`,
    create: "/Asignaciones",
  },

  cicloAcademico: {
    getAll: "/CiclosAcademicos",
    getById: (id) => `/CiclosAcademicos/${id}`,
    getEstados: "/CiclosAcademicos/estados",
    create: "/CiclosAcademicos",
    update: (id) => `/CiclosAcademicos/${id}`,
    delete: (id) => `/CiclosAcademicos/${id}`,
  },
  dashboardAcademico: {
    getDashboardAcademico: "/DashboardAcademico",
  },
  seguimiento: {
    get: "/seguimientos",
  },
  revisor: {
    getAll: "/Revisores",
    getById: (id) => `/Revisores/${id}`,
  },
  piloto: {
    getAllCoordinacion: "/Pilotos/coordinacion",
    getDetailCoordinacion: (id) => `/Pilotos/coordinacion/${id}`,
  },
  revision: {
    getAllUsuarios: "/Revisiones/usuarios",

    getDetailByAsignacion: (asignacionId) =>
      `/Revisiones/asignaciones/${asignacionId}/detalle`,

    create: (asignacionId) => `/Revisiones/asignaciones/${asignacionId}`,

    requestReviewerChange: (asignacionId) =>
      `/Revisiones/asignaciones/${asignacionId}/solicitar-cambio-revisor`,
  },
  propuestasHistoricas: {
    getAll: "/PropuestasHistoricas",
    getById: (id) => `/PropuestasHistoricas/${id}`,
  },
};
