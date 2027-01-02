export const API_ROUTES = {
  // ==========================================
  // AUTENTICACIÓN
  // ==========================================
  auth: {
    login: "/auth",
    session: "/auth/session",
    logout: "/auth/logout",
  },

  // ==========================================
  // DASHBOARD
  // ==========================================
  dashboardAcademico: {
    getDashboardAcademico: "/DashboardAcademico",
  },

  // ==========================================
  // GESTIÓN ACADÉMICA
  // ==========================================

  // Usuarios
  usuario: {
    getAll: "/usuarios",
      getRolesDisponibles: "/usuarios/roles-disponibles",
    getById: (id) => `/usuarios/${id}`,
    create: "/usuarios",
    update: (id) => `/usuarios/${id}`,
    delete: (id) => `/usuarios/${id}`,
  },

  // Perfiles docentes
  perfilDocente: {
    getAll: "/PerfilDocente",
    getById: (id) => `/PerfilDocente/${id}`,
    getPersonasDisponibles: "/PerfilDocente/personas-disponibles",
    getTiposTrabajoTitulacion: "/PerfilDocente/tipos-trabajo-titulacion",
    create: "/PerfilDocente",
    reactivar: (personaId) => `/PerfilDocente/personas/${personaId}/reactivar`,
    update: (id) => `/PerfilDocente/${id}`,
    delete: (id) => `/PerfilDocente/${id}`,
  },

  // Perfil de usuario
  perfilUsuario: {
    getProfile: "/PerfilUsuario",
    updateProfile: "/PerfilUsuario",
    updatePassword: "/PerfilUsuario/password",
  },

  // Roles
  rol: {
    getAll: "/roles",
    getById: (id) => `/rol/${id}`,
    create: "/rol",
    update: (id) => `/rol/${id}`,
    delete: (id) => `/rol/${id}`,
  },

  // Estudiantes
  estudiante: {
    getAll: "/Estudiantes",
    getParaSelector: "/Estudiantes/selector",
    getById: (id) => `/Estudiantes/${id}`,
    create: "/Estudiantes",
    update: (id) => `/Estudiantes/${id}`,
    delete: (id) => `/Estudiantes/${id}`,
  },

  // Propuestas
  propuesta: {
    getAll: "/Propuestas",
    getById: (id) => `/Propuestas/${id}`,
    create: "/Propuestas",
    update: (id) => `/Propuestas/${id}`,
    delete: (id) => `/Propuestas/${id}`,
  },

  // Ciclos académicos
  cicloAcademico: {
    getAll: "/CiclosAcademicos",
    getVigente: "/CiclosAcademicos/vigente",
    getById: (id) => `/CiclosAcademicos/${id}`,
    getEstados: "/CiclosAcademicos/estados",
    create: "/CiclosAcademicos",
    update: (id) => `/CiclosAcademicos/${id}`,
    delete: (id) => `/CiclosAcademicos/${id}`,
  },

  // Gestión de investigación
  areaConocimiento: {
    getAll: "/AreasConocimiento",
    getById: (id) => `/AreasConocimiento/${id}`,
    create: "/AreasConocimiento",
    update: (id) => `/AreasConocimiento/${id}`,
    delete: (id) => `/AreasConocimiento/${id}`,
  },
  lineaInvestigacion: {
    getAll: "/LineasInvestigacion",
    getById: (id) => `/LineasInvestigacion/${id}`,
    create: "/LineasInvestigacion",
    update: (id) => `/LineasInvestigacion/${id}`,
    delete: (id) => `/LineasInvestigacion/${id}`,
  },
  sublineaInvestigacion: {
    getAll: "/LineasInvestigacion/sublineas",
    getById: (id) => `/LineasInvestigacion/sublineas/${id}`,
    create: "/LineasInvestigacion/sublineas",
    update: (id) => `/LineasInvestigacion/sublineas/${id}`,
    delete: (id) => `/LineasInvestigacion/sublineas/${id}`,
  },
  versionPropuesta: {
    create: (propuestaId) => `/VersionesPropuesta/propuesta/${propuestaId}`,
  },

  // Pilotos
  piloto: {
    getAllCoordinacion: "/Pilotos/coordinacion",
    getDetailCoordinacion: (id) => `/Pilotos/coordinacion/${id}`,
  },

  // ==========================================
  // REVISIÓN ACADÉMICA
  // ==========================================

  // Revisores
  revisor: {
    getAll: "/Revisores",
    getById: (id) => `/Revisores/${id}`,
    getCandidatesForAssignment: "/Revisores/candidatos",
  },

  // Asignaciones
  asignacion: {
    getAll: "/Asignaciones",
    getById: (id) => `/Asignaciones/${id}`,
    create: "/Asignaciones",
  },

  // Revisiones
  revision: {
    getAllUsuarios: "/Revisiones/usuarios",

    getDetailByAsignacion: (asignacionId) =>
      `/Revisiones/asignaciones/${asignacionId}/detalle`,

    create: (asignacionId) => `/Revisiones/asignaciones/${asignacionId}`,

    requestReviewerChange: (asignacionId) =>
      `/Revisiones/asignaciones/${asignacionId}/solicitar-cambio-revisor`,
  },

  // Seguimiento
  seguimiento: {
    get: "/seguimientos",
  },

  // ==========================================
  // HERRAMIENTAS
  // ==========================================

  // Propuestas históricas
  propuestasHistoricas: {
    getAll: "/PropuestasHistoricas",
    getById: (id) => `/PropuestasHistoricas/${id}`,
  },
};
