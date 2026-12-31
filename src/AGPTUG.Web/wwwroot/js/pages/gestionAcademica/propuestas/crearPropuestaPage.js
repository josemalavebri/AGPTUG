// ======================================================
// IMPORTACIONES
// ======================================================

import propuestaFormComponent from "./propuestaFormComponent.js";
import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import sublineasService from "../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import lineasService from "../../../services/gestionInvestigacion/lineasInvestigacionService.js";
import estudianteService from "../../../services/gestionAcademica/estudianteService.js";
import pilotoService from "../../../services/gestionAcademica/pilotoService.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./propuestasDom.js";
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
    propuestaService: options.propuestaService ?? propuestaService,
    sublineasService: options.sublineasService ?? sublineasService,
    lineasService: options.lineasService ?? lineasService,
    estudianteService: options.estudianteService ?? estudianteService,
    pilotoService: options.pilotoService ?? pilotoService,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES,
  };
};

const createContext = (dom, dependencies, onError) => {
  return {
    dom,
    dependencies,
    onError,
    state: { pendingSubmissions: new Set() },
    components: {},
  };
};

const initializeState = (context) => {
  context.components.propuestaForm = null;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return (
    Boolean(dom && dom.appRoot) &&
    propuestaFormComponent.validateDom(dom.components.propuestaFormComponent)
  );
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(
    errors.normalizeClientError(error),
    options,
  );
};

const loadSublineas = async (context) => {
  const [lineas, sublineas] = await Promise.all([
    context.dependencies.lineasService.getAll(),
    context.dependencies.sublineasService.getAll(),
  ]);
  propuestaFormComponent.setLineasYSublineas(
    context.components.propuestaForm,
    lineas,
    sublineas,
  );
  return { success: true };
};

const handleSubmit = async (context) => {
  if (!propuestaFormComponent.validate(context.components.propuestaForm)) {
    return false;
  }
  const request = propuestaFormComponent.getFormData(
    context.components.propuestaForm,
  );
  propuestaFormComponent.setSubmitting(context.components.propuestaForm, true);
  try {
    await context.dependencies.propuestaService.create(request);
    await context.dependencies.alertUI.success(
      "Propuesta registrada correctamente.",
    );
    context.dependencies.browser.location.href = "/Propuesta";
  } catch (error) {
    return context.onError(error, {
      renderValidation: () =>
        propuestaFormComponent.showServerErrors(
          context.components.propuestaForm,
          error,
        ),
    });
  } finally {
    propuestaFormComponent.setSubmitting(
      context.components.propuestaForm,
      false,
    );
  }
  return { success: true };
};

const handleFormSubmit = async (context, event) => {
  if (context.state.pendingSubmissions.has("handleFormSubmit")) {
    event.preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormSubmit");
  try {
    event.preventDefault();
    return await handleSubmit(context);
  } catch (error) {
    return context.onError(errors.normalizeClientError(error));
  } finally {
    context.state.pendingSubmissions.delete("handleFormSubmit");
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context) => {
  initFormSubmitEvent(context);
  return true;
};

const initFormSubmitEvent = (context) => {
  context.components.propuestaForm.dom.form.addEventListener(
    "submit",
    handleFormSubmit.bind(null, context),
  );
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initComponents = (context) => {
  context.components.propuestaForm = propuestaFormComponent.init(
    context.dom.components.propuestaFormComponent,
    context.dependencies,
    context.onError,
  );
  return Boolean(context.components.propuestaForm);
};

const initializePage = async (context) => {
  initEvent(context);
  return await loadSublineas(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initCrearPropuestaPageDom(dependencies.root);
  if (!validateDom(dom)) return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  initializeState(context);
  if (!initComponents(context)) return { success: false, reason: "dom" };
  const result = await initializePage(context);
  if (result === false || result === null)
    return { success: false, reason: "initialization" };
  else if (result?.success === false) return result;
  return { success: true };
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePageFlow(dependencies);
    return result;
  } catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
