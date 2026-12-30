// ======================================================
// IMPORTACIONES
// ======================================================

import authService from "../../services/auth/authService.js";
import alertUI from "../../components/ui/feedback/alert.js";
import showValidationErrors from "../../components/ui/forms/validationErrors.js";
import { renderFieldError } from "../../components/ui/forms/formControls.js";
import authFormValidation from "./authFormValidation.js";
import pageDom from "./authDom.js";
import errors from "../../infrastructure/errors.js";
import { MESSAGES } from "../../constants/messages.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const getDependencies = (options) => {
  const browser = options.browser ?? globalThis.window;
  return {
    root: options.root ?? browser?.document,
    browser,
    bootstrap: options.bootstrap ?? browser?.bootstrap,
    handleError: options.handleError,
    authService: options.authService ?? authService,
    alertUI: options.alertUI ?? alertUI,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set() }, components: {} };
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.correoElement && dom.passwordElement && dom.appElement && dom.form && dom.appRoot);
};

const getFields = (context) => ({ identificador: context.dom.correoElement, password: context.dom.passwordElement });

const renderFieldState = (input, message) => {
  const feedback = input.parentElement?.nextElementSibling;
  renderFieldError(input, message ?? null, feedback);
  feedback?.classList.toggle("d-block", Boolean(message));
  input.classList.remove("is-valid");
};

const validate = (context, changedField = null) => {
  const validation = authFormValidation.validate({
    identificador: context.dom.correoElement.value,
    password: context.dom.passwordElement.value
  });
  Object.entries(getFields(context)).forEach(([field, input]) => {
    if (!changedField || changedField === field)
      renderFieldState(input, validation[field]);
  });
  return Object.keys(validation).length === 0;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const handleFormSubmit = async (context, event) => {
  if (context.state.pendingSubmissions.has("handleFormSubmit")) {
    event.preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormSubmit");
  try {
    event.preventDefault();
    if (!validate(context))
      return { success: false, reason: "invalid" };
    const correo = context.dom.correoElement.value;
    const password = context.dom.passwordElement.value;
    await context.dependencies.authService.login({ correo, password });
    context.dependencies.browser.location.href = context.dom.appElement.dataset.redirectUrl;
    return true;
  }
  catch (error) {
    if (error?.status === 401 && error?.code === "AccountNotFound") {
      renderFieldState(context.dom.correoElement, MESSAGES.ERROR.ACCOUNT_NOT_FOUND);
      context.dom.correoElement.focus();
      return { success: false, reason: "accountNotFound", handled: true, displayed: true };
    }
    if (error?.status === 401 && error?.code === "InvalidCredentials") {
      const message = MESSAGES.ERROR.INCORRECT_PASSWORD;
      renderFieldState(context.dom.passwordElement, message);
      context.dom.passwordElement.focus();
      return { success: false, reason: "invalidCredentials", handled: true, displayed: true };
    }
    return context.onError(error, {
      renderValidation: () => context.dependencies.showValidationErrors(context.dom.form, error, {
        identificador: context.dom.correoElement,
        password: context.dom.passwordElement
      })
    });
  }
  finally {
    context.state.pendingSubmissions.delete("handleFormSubmit");
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initFormSubmitEvent = (context) => {
  context.dom.form.addEventListener("submit", handleFormSubmit.bind(null, context));
  return true;
};

const initEvent = (context) => {
  initFormSubmitEvent(context);
  Object.entries(getFields(context)).forEach(([field, input]) => {
    for (const eventName of ["input", "change"]) {
      input.addEventListener(eventName, async () => {
        try { return validate(context, field); }
        catch (error) { return context.onError(errors.normalizeClientError(error)); }
      });
    }
  });
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  if (!context.dom.form)
    return false;
  initEvent(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initAuthPageDom(dependencies.root);
  if (!validateDom(dom))
    return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  const result = await initializePage(context);
  if (result === false || result === null)
    return { success: false, reason: "initialization" };
  else if (result?.success === false)
    return result;
  return { success: true };
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePageFlow(dependencies);
    return result;
  }
  catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
