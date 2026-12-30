// ======================================================
// IMPORTACIONES
// ======================================================

import usuarioFormulario from "./usuarioFormComponent.js";
import perfilDocenteFormulario from "./usuarioPerfilDocenteComponent.js";
import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import rolService from "../../../services/gestionUsuarios/rolService.js";
import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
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
    perfilDocenteService: options.perfilDocenteService ?? perfilDocenteService,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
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
    usuarioFormulario.validateDom(dom.components.usuarioFormulario) &&
    perfilDocenteFormulario.validateDom(dom.components.perfilDocente);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadRoles = async (context) => {
  const roles = await context.dependencies.rolService.getAll();
  usuarioFormulario.renderRoles(context.components.usuarioFormulario, roles);
  return { success: true };
};

const loadPerfilCatalogs = async (context) => {
  const [tipos, areas] = await Promise.all([
    context.dependencies.perfilDocenteService.getTiposTrabajoTitulacion(),
    context.dependencies.perfilDocenteService.getAreasConocimiento()
  ]);
  perfilDocenteFormulario.renderCatalogs(context.components.perfilDocente, tipos, areas);
  return { success: true };
};

const handleSubmit = async (context, request) => {
  if (!perfilDocenteFormulario.validate(context.components.perfilDocente))
    return { success: false, reason: "validation" };
  const perfilDocente = perfilDocenteFormulario.getData(context.components.perfilDocente);
  if (perfilDocente)
    request.perfilDocente = perfilDocente;
  usuarioFormulario.setLoading(context.components.usuarioFormulario, true);
  try {
    await context.dependencies.usuarioService.create(request);
    await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.SAVE);
    context.dependencies.browser.location.href = "/Usuario";
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => usuarioFormulario.showServerErrors(
      context.components.usuarioFormulario, error,
      perfilDocenteFormulario.getValidationFields(context.components.perfilDocente)) });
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
    requirePassword: true,
    validateWithServer: true
  });
  perfilDocenteFormulario.initEvents(context.components.perfilDocente, loadPerfilCatalogs.bind(null, context));
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.usuarioFormulario = usuarioFormulario.init(context.dom.components.usuarioFormulario, context.dependencies, context.onError);
  if (!context.components.usuarioFormulario)
    return false;
  context.components.perfilDocente = perfilDocenteFormulario.init(context.dom.components.perfilDocente, context.onError);
  if (!context.components.perfilDocente)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initEvents(context);
  return await loadRoles(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initCrearUsuarioPageDom(dependencies.root);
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
