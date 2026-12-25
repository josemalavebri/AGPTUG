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

export default {
  createBackendError,
  createTimeoutError,
  createNetworkError,
  createClientError,
};
