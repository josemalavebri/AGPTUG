// ======================================================
// IMPORTACIONES
// ======================================================

import viewComponent from "./seguimientoViewComponent.js";
import seguimientoService from "../../../services/revisionAcademica/seguimientoService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./seguimientoDom.js";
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
    seguimientoService: options.seguimientoService ?? seguimientoService,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    viewComponent.validateDom(dom);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadSeguimiento = async (context) => {
  try {
    const response = await context.dependencies.seguimientoService.get();
    if (!response) {
      throw new Error("La respuesta del seguimiento está vacía.");
    }
    viewComponent.renderSeguimiento(context.components.view, response);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.view = viewComponent.init(context.dom, context.dependencies, context.onError);
  return Boolean(context.components.view);
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  return await loadSeguimiento(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initSeguimientoPageDom(dependencies.root);
  if (!validateDom(dom))
    return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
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
