export const API_ROUTES = {
  auth: {
    login: "/auth",
    logout: "/auth/logout",
  },
  usuario: {
    getAll: "/usuario",
    getById: (id) => `/usuario/${id}`,
    create: "/usuario",
    update: (id) => `/usuario/${id}`,
    delete: (id) => `/usuario/${id}`,
  },
};
