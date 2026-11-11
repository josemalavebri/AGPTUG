import { MESSAGES } from "../constants/messages.js";

const ERROR_MESSAGES = {
  Network: MESSAGES.ERROR.NETWORK,
  Timeout: MESSAGES.ERROR.TIMEOUT,

  Validation: MESSAGES.ERROR.VALIDATION,
  BusinessRule: MESSAGES.ERROR.BUSINESS_RULE,
  NotFound: MESSAGES.ERROR.NOT_FOUND,
  Conflict: MESSAGES.ERROR.CONFLICT,
  Forbidden: MESSAGES.ERROR.FORBIDDEN,
  Unauthorized: MESSAGES.ERROR.UNAUTHORIZED,

  Infrastructure: MESSAGES.ERROR.INFRASTRUCTURE,
  PersistenceRead: MESSAGES.ERROR.PERSISTENCE_READ,
  PersistenceWrite: MESSAGES.ERROR.PERSISTENCE_WRITE,
  Concurrency: MESSAGES.ERROR.CONCURRENCY,

  InvalidCredentials: MESSAGES.ERROR.INVALID_CREDENTIALS,
  InvalidToken: MESSAGES.ERROR.INVALID_TOKEN,

  InternalError: MESSAGES.ERROR.INTERNAL,
};

function getErrorMessage(error) {
  return ERROR_MESSAGES[error.code] ?? MESSAGES.ERROR.GENERIC;
}

export default {
  getErrorMessage,
};
