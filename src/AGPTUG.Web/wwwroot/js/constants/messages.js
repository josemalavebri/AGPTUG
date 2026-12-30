export const MESSAGES = {
  SUCCESS: {
    SAVE: "Registro guardado correctamente",
    UPDATE: "Registro actualizado correctamente",
    DELETE: "Registro eliminado correctamente",
    FETCH: "Datos obtenidos correctamente",
  },

  ERROR: {
    GENERIC: "Ha ocurrido un error inesperado",

    NETWORK: "Error de conexión con el servidor",
    TIMEOUT: "La solicitud ha tardado demasiado",

    VALIDATION: "Los datos proporcionados no son válidos",
    BUSINESS_RULE: "No se puede realizar esta operación",
    NOT_FOUND: "Recurso no encontrado",
    CONFLICT: "El recurso ya existe o presenta un conflicto",
    UNAUTHORIZED: "No autorizado, inicie sesión nuevamente",
    FORBIDDEN: "No tiene permisos para realizar esta acción",

    PERSISTENCE_READ: "No se pudo consultar la información",
    PERSISTENCE_WRITE: "No se pudo guardar la información",

    INFRASTRUCTURE: "Ocurrió un error en un servicio del sistema",

    CONCURRENCY: "El registro fue modificado por otro usuario",

    INVALID_CREDENTIALS: "Correo o contraseña incorrectos",
    ACCOUNT_NOT_FOUND: "El correo electrónico o cédula que ingresaste no está conectado a una cuenta.",
    INCORRECT_PASSWORD: "La contraseña no es correcta",

    INTERNAL: "Error interno del servidor",
  },

  CONFIRM: {
    DELETE: "¿Está seguro de eliminar este registro?",
    LOGOUT: "¿Desea cerrar sesión?",
  },

  INFO: {
    LOADING: "Cargando información...",
    EMPTY: "No existen datos para mostrar",
  },
};

export const ALERT_TYPES = {
  SUCCESS: "success",
  ERROR: "error",
  INFO: "info",
  WARNING: "warning",
};
