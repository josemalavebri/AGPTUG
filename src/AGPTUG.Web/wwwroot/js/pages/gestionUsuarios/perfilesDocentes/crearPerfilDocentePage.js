// ======================================================
// IMPORTACIONES
// ======================================================

import perfilDocenteForm from "./perfilDocenteFormComponent.js";
import usuarioSelectorModal from "./usuarioSelectorModal.js";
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
    bootstrap: options.bootstrap ?? browser?.bootstrap ?? globalThis.bootstrap,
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
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    perfilDocenteForm.validateDom(dom.components.perfilDocenteForm) &&
    usuarioSelectorModal.validateDom(dom.components.usuarioSelectorModal);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const handleSubmit = async (context, request) => {
  perfilDocenteForm.setLoading(context.components.perfilDocenteForm, true);
  try {
    await context.dependencies.perfilDocenteService.create(request);
    await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.SAVE);
    context.dependencies.browser.location.href = "/Usuario";
  }
  catch (error) {
    await context.onError(error, { renderValidation: () => perfilDocenteForm.showServerErrors(context.components.perfilDocenteForm, error) });
    return false;
  }
  finally {
    perfilDocenteForm.setLoading(context.components.perfilDocenteForm, false);
  }
  return { success: true };
};

const handlePersonaSelection = async (context, persona) => {
  if (persona.tienePerfilInactivo === true) {
    try {
      await context.dependencies.perfilDocenteService.reactivar(Number(persona.id));
      context.dependencies.browser.location.href = "/Usuario";
      return true;
    }
    catch (error) {
      await context.onError(error);
      return false;
    }
  }

  const select = context.dom.components.perfilDocenteForm.personaSelect;
  select.value = String(persona.id);
  select.dispatchEvent(new Event("change", { bubbles: true }));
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
  context.components.usuarioSelectorModal = usuarioSelectorModal.init(
    context.dom.components.usuarioSelectorModal, context.dependencies, context.onError,
    {
      getPersonas: () => context.components.perfilDocenteForm.state.personasDisponibles,
      onSelect: handlePersonaSelection.bind(null, context)
    });
  if (!context.components.usuarioSelectorModal)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initEvents(context);
  const result = await perfilDocenteForm.loadCatalogs(context.components.perfilDocenteForm, {
    personas: true
  });
  const personaId = Number(new URLSearchParams(context.dependencies.browser.location?.search ?? "").get("personaId"));
  if (Number.isInteger(personaId) && personaId > 0)
    context.dom.components.perfilDocenteForm.personaSelect.value = String(personaId);
  perfilDocenteForm.renderCreateMode(context.components.perfilDocenteForm);
  return result;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initCrearPerfilDocentePageDom(dependencies.root);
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
