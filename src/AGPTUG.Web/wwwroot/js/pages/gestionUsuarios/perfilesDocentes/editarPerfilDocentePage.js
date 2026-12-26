// ======================================================
// IMPORTACIONES
// ======================================================

import perfilDocenteForm from "./perfilDocenteFormComponent.js";
import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./perfilesDocentesDom.js";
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
    perfilDocenteService: options.perfilDocenteService ?? perfilDocenteService,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.perfilDocenteId = Number(context.dom.app?.dataset.perfilDocenteId);
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.app && dom.appRoot) &&
    perfilDocenteForm.validateDom(dom.components.perfilDocenteForm);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadPerfilDocente = async (context) => {
  if (!Number.isInteger(context.state.perfilDocenteId) || context.state.perfilDocenteId <= 0) {
    throw new Error("El identificador del perfil docente no es válido.");
  }
  const perfil = await context.dependencies.perfilDocenteService.getById(context.state.perfilDocenteId);
  if (!perfil) {
    throw new Error("No se encontró el perfil docente.");
  }
  perfilDocenteForm.setData(context.components.perfilDocenteForm, perfil);
  return { success: true };
};

const handleSubmit = async (context, request) => {
  perfilDocenteForm.setLoading(context.components.perfilDocenteForm, true);
  try {
    const { personaId, ...updateRequest } = request;
    await context.dependencies.perfilDocenteService.update(context.state.perfilDocenteId, updateRequest);
    await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.UPDATE);
    context.dependencies.browser.location.href = "/PerfilDocente";
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => perfilDocenteForm.showServerErrors(context.components.perfilDocenteForm, error) });
  }
  finally {
    perfilDocenteForm.setLoading(context.components.perfilDocenteForm, false);
  }
  return { success: true };
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  perfilDocenteForm.initEvents(context.components.perfilDocenteForm, handleSubmit.bind(null, context));
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.perfilDocenteForm = perfilDocenteForm.init(context.dom.components.perfilDocenteForm, context.dependencies, context.onError);
  if (!context.components.perfilDocenteForm)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initEvents(context);
  await perfilDocenteForm.loadCatalogs(context.components.perfilDocenteForm);
  return await loadPerfilDocente(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initEditarPerfilDocentePageDom(dependencies.root);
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
