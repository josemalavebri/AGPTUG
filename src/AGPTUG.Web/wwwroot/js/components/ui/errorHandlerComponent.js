// ======================================================
// IMPORTACIONES
// ======================================================

import alertUI from "./alert.js";
import errorMessages from "../../utils/errorMessages.js";

// ======================================================
// CLASIFICACIÓN Y PRESENTACIÓN
// ======================================================

const isValidationError = (error) => {
  return error?.code === "Validation" && (error.status == null || error.status === 400);
};

const renderFallback = (context) => {
  if (!context.fallbackAlert) return false;
  try {
    context.fallbackAlert(context.messages.getErrorMessage(null));
    return true;
  } catch {
    return false;
  }
};

const renderError = async (context, error) => {
  try {
    await context.alerts.error(context.messages.getErrorMessage(error));
    return true;
  } catch {
    return renderFallback(context);
  }
};

const handle = async (context, error, options = {}) => {
  const validation = isValidationError(error);

  if (validation && options.renderValidation) {
    try {
      const displayed = options.renderValidation(error);
      if (displayed) return { success: false, reason: "validation", handled: true, displayed: true };
    } catch {
      const displayed = await renderError(context, null);
      return { success: false, reason: "internal", handled: true, displayed };
    }
  }

  const displayed = await renderError(context, error);
  const reason = options.reason ?? (error?.code === "ClientError" ? "internal" : "request");
  return { success: false, reason, handled: true, displayed };
};

// ======================================================
// INICIALIZACIÓN DEL COMPONENTE
// ======================================================

const init = (dependencies = {}) => {
  const context = {
    alerts: dependencies.alerts ?? alertUI,
    messages: dependencies.messages ?? errorMessages,
    fallbackAlert: dependencies.fallbackAlert,
  };
  return handle.bind(null, context);
};

export default { init };
