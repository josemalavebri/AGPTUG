import { MESSAGES } from "../../constants/messages.js";

// ======================================================
// MENSAJES PERMITIDOS
// ======================================================

const ERROR_MESSAGES = {
  ClientError: MESSAGES.ERROR.GENERIC,
  Network: MESSAGES.ERROR.NETWORK,
  Timeout: MESSAGES.ERROR.TIMEOUT,
  Validation: MESSAGES.ERROR.VALIDATION,
  BadRequest: MESSAGES.ERROR.VALIDATION,
  InvalidOperation: MESSAGES.ERROR.BUSINESS_RULE,
  BusinessRule: MESSAGES.ERROR.BUSINESS_RULE,
  NotFound: MESSAGES.ERROR.NOT_FOUND,
  Conflict: MESSAGES.ERROR.CONFLICT,
  Forbidden: MESSAGES.ERROR.FORBIDDEN,
  UnauthorizedAction: MESSAGES.ERROR.FORBIDDEN,
  Unauthorized: MESSAGES.ERROR.UNAUTHORIZED,
  Infrastructure: MESSAGES.ERROR.INFRASTRUCTURE,
  PersistenceRead: MESSAGES.ERROR.PERSISTENCE_READ,
  PersistenceWrite: MESSAGES.ERROR.PERSISTENCE_WRITE,
  Concurrency: MESSAGES.ERROR.CONCURRENCY,
  InvalidCredentials: MESSAGES.ERROR.INVALID_CREDENTIALS,
  AccountNotFound: MESSAGES.ERROR.ACCOUNT_NOT_FOUND,
  InternalError: MESSAGES.ERROR.INTERNAL,
};

const HTTP_MESSAGES = {
  400: MESSAGES.ERROR.VALIDATION,
  401: MESSAGES.ERROR.UNAUTHORIZED,
  403: MESSAGES.ERROR.FORBIDDEN,
  404: MESSAGES.ERROR.NOT_FOUND,
  409: MESSAGES.ERROR.CONFLICT,
  422: MESSAGES.ERROR.BUSINESS_RULE,
  503: MESSAGES.ERROR.INFRASTRUCTURE,
};

const HTTP_ERROR_CODES = {
  400: ["Validation", "BadRequest", "InvalidOperation"],
  401: ["Unauthorized", "InvalidCredentials", "AccountNotFound"],
  403: ["Forbidden", "UnauthorizedAction"],
  404: ["NotFound"],
  409: ["Conflict", "Concurrency"],
  422: ["BusinessRule"],
  500: ["PersistenceRead", "PersistenceWrite", "InternalError"],
  503: ["Infrastructure"],
};

// ======================================================
// SELECCIÓN DEL MENSAJE
// ======================================================

const getErrorMessage = (error) => {
  const code = error?.code;
  const status = error?.status;
  const httpError = Number.isInteger(status) && status >= 400;
  const matchesStatus = Object.hasOwn(HTTP_ERROR_CODES, status) && HTTP_ERROR_CODES[status].includes(code);

  if (httpError && !matchesStatus) {
    if (Object.hasOwn(HTTP_MESSAGES, status)) return HTTP_MESSAGES[status];
    return status >= 500 ? MESSAGES.ERROR.INTERNAL : MESSAGES.ERROR.GENERIC;
  }

  if (typeof code === "string" && Object.hasOwn(ERROR_MESSAGES, code)) {
    return ERROR_MESSAGES[code];
  }

  if (Number.isInteger(status) && Object.hasOwn(HTTP_MESSAGES, status)) {
    return HTTP_MESSAGES[status];
  }

  return MESSAGES.ERROR.GENERIC;
};

export default { getErrorMessage };
