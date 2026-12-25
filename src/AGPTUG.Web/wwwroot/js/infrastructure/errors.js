function createBackendError(status, data) {
  const backendError = data?.error;

  return {
    status,
    code: backendError?.code ?? "HTTP_ERROR",
    message: backendError?.message ?? "Ocurrió un error.",
    validationErrors: backendError?.validationErrors ?? null,
    data,
  };
}

function createTimeoutError() {
  return {
    status: null,
    code: "Timeout",
    message: "La solicitud tardó demasiado.",
    data: null,
  };
}

function createNetworkError() {
  return {
    status: null,
    code: "Network",
    message: "No se pudo conectar con el servidor.",
    data: null,
  };
}

function createClientError(cause) {
  if (cause?.code === "ClientError") return cause;

  const error = new Error("Error interno de la interfaz.", { cause });
  error.name = "ClientError";
  error.code = "ClientError";
  return error;
}

const isValidationError = (error) => {
  return error?.code === "Validation" && (error.status == null || error.status === 400);
};

const normalizeClientError = (error) => {
  return error?.code || error?.status ? error : createClientError(error);
};

export default {
  normalizeClientError,
  isValidationError,
  createBackendError,
  createTimeoutError,
  createNetworkError,
  createClientError,
};
