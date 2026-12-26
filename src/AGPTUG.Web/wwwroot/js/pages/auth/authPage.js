// ======================================================
// IMPORTACIONES
// ======================================================

import authService from "../../services/auth/authService.js";
import alertUI from "../../components/ui/feedback/alert.js";
import showValidationErrors from "../../components/ui/forms/validationErrors.js";
import pageDom from "./authDom.js";
import errors from "../../infrastructure/errors.js";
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
    if (context.dom.errorAlert) {
      context.dom.errorAlert.classList.add("d-none");
    }
    const correo = context.dom.correoElement.value;
    const password = context.dom.passwordElement.value;
    await context.dependencies.authService.login({ correo, password });
    context.dependencies.browser.location.href = context.dom.appElement.dataset.redirectUrl;
    return true;
  }
  catch (error) {
    return context.onError(error, {
      renderValidation: () => context.dependencies.showValidationErrors(context.dom.form, error, {
        correo: context.dom.correoElement,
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
