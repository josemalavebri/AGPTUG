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
    getAll: "/rol",
    getById: (id) => `/rol/${id}`,
    create: "/rol",
    update: (id) => `/rol/${id}`,
    delete: (id) => `/rol/${id}`,
  },
};
