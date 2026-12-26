// ======================================================
// IMPORTACIONES
// ======================================================

import usuarioFormulario from "./usuarioFormComponent.js";
import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import rolService from "../../../services/gestionUsuarios/rolService.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./usuariosDom.js";
import errors from "../../../infrastructure/errors.js";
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
    usuarioService: options.usuarioService ?? usuarioService,
    rolService: options.rolService ?? rolService,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.usuarioId = Number(context.dom.app?.dataset.usuarioId);
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.app && dom.appRoot) &&
    usuarioFormulario.validateDom(dom.components.usuarioFormulario);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadData = async (context) => {
  if (!Number.isInteger(context.state.usuarioId) || context.state.usuarioId <= 0) {
    throw new Error("El identificador del usuario no es válido.");
  }
  const [usuario, roles] = await Promise.all([
    context.dependencies.usuarioService.getById(context.state.usuarioId),
    context.dependencies.rolService.getAll(),
  ]);
  usuarioFormulario.renderRoles(context.components.usuarioFormulario, roles);
  usuarioFormulario.setData(context.components.usuarioFormulario, usuario);
  return { success: true };
};

const handleSubmit = async (context, request) => {
  usuarioFormulario.setLoading(context.components.usuarioFormulario, true);
  try {
    await context.dependencies.usuarioService.update(context.state.usuarioId, request);
    await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.UPDATE);
    context.dependencies.browser.location.href = "/Usuario";
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => usuarioFormulario.showServerErrors(context.components.usuarioFormulario, error) });
  }
  finally {
    usuarioFormulario.setLoading(context.components.usuarioFormulario, false);
  }
  return { success: true };
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  usuarioFormulario.initEvents(context.components.usuarioFormulario, handleSubmit.bind(null, context), {
    requirePassword: false
  });
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.usuarioFormulario = usuarioFormulario.init(context.dom.components.usuarioFormulario, context.dependencies, context.onError);
  if (!context.components.usuarioFormulario)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initEvents(context);
  return await loadData(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initEditarUsuarioPageDom(dependencies.root);
  if (!validateDom(dom))
    return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  initializeState(context);
  if (!initComponents(context))
    return { success: false, reason: "dom" };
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
