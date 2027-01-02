// ======================================================
// IMPORTACIONES
// ======================================================

import propuestaFormComponent from "./propuestaFormComponent.js";
import estudianteService from "../../../services/gestionAcademica/estudianteService.js";
import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import sublineasService from "../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import lineasService from "../../../services/gestionInvestigacion/lineasInvestigacionService.js";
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
    estudianteService: options.estudianteService ?? estudianteService,
    propuestaService: options.propuestaService ?? propuestaService,
    sublineasService: options.sublineasService ?? sublineasService,
    lineasService: options.lineasService ?? lineasService,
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
  context.state.propuestaId = Number(context.dom.app?.dataset.propuestaId);
  context.state.propuestaActual = null;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return (
    Boolean(dom && dom.app && dom.appRoot) &&
    propuestaFormComponent.validateDom(dom.components.propuestaFormComponent)
  );
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const populateForm = (context, propuesta, pilotoAntecedente, estudiantes) => {
  propuestaFormComponent.setData(context.components.propuestaForm, propuesta, pilotoAntecedente, estudiantes);
  propuestaFormComponent.setPilotReadonly(context.components.propuestaForm);
  return true;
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

const loadEstudiantes = async (context, propuesta) => {
  const participantes = propuesta.participantes ?? [];
  return Promise.all([0, 1].map(async (index) => {
    const participante = participantes[index];
    const id = participante?.estudianteId ?? participante?.id ?? propuesta.estudiantesIds?.[index];
    if (!id) return null;
    try {
      const estudiante = await context.dependencies.estudianteService.getById(id);
      return estudiante?.activo === true ? estudiante : null;
    } catch (error) {
      if (error.status === 404) return null;
      throw error;
    }
  }));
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

const loadPropuesta = async (context) => {
  const propuesta =
    await context.dependencies.propuestaService.getById(
      context.state.propuestaId,
    );
  if (!propuesta) {
    throw new Error("No se encontró la propuesta solicitada.");
  }
  const antecedenteId = propuesta.propuestaPilotoAntecedenteId;
  const pilotoAntecedente = antecedenteId
    ? await context.dependencies.pilotoService.getDetail(antecedenteId)
    : null;
  context.state.antecedenteNoDisponible = Boolean(
    antecedenteId && (pilotoAntecedente?.activo !== true || pilotoAntecedente.id !== antecedenteId),
  );
  const estudiantes = await loadEstudiantes(context, propuesta);
  populateForm(context, propuesta,
    context.state.antecedenteNoDisponible ? null : pilotoAntecedente, estudiantes);
  context.state.propuestaActual = propuesta;
  if (context.state.antecedenteNoDisponible) {
    const saveButton = context.components.propuestaForm.dom.saveButton;
    saveButton.disabled = true;
    saveButton.textContent = "El piloto antecedente no está activo";
    return { success: true };
  }
  if ((context.state.propuestaActual.versionActual?.numeroVersion ?? 0) >= 2) {
    const saveButton = context.components.propuestaForm.dom.saveButton;
    saveButton.disabled = true;
    saveButton.textContent = "La propuesta ya tiene dos versiones";
  }
  return { success: true };
};

const handleSubmit = async (context) => {
  if (!context.state.propuestaActual || context.state.antecedenteNoDisponible ||
    (context.state.propuestaActual.versionActual?.numeroVersion ?? 0) >= 2)
    return { success: false, reason: "version-limit" };
  if (!propuestaFormComponent.validate(context.components.propuestaForm))
    return false;
  const request = propuestaFormComponent.getFormData(
    context.components.propuestaForm,
  );
  propuestaFormComponent.setSubmitting(context.components.propuestaForm, true);
  try {
    await context.dependencies.propuestaService.update(
      context.state.propuestaId,
      request,
    );
    context.dependencies.alertUI.success(
      "Propuesta actualizada correctamente.",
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
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.propuestaForm = propuestaFormComponent.init(
    context.dom.components.propuestaFormComponent,
    context.dependencies,
    context.onError,
  );
  if (!context.components.propuestaForm) return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  if (!context.components.propuestaForm) return false;
  if (
    !Number.isInteger(context.state.propuestaId) ||
    context.state.propuestaId <= 0
  ) {
    return context.onError(
      errors.createClientError(new Error("No se pudo completar la operación.")),
    );
  }
  initEvent(context);
  await loadSublineas(context);
  return await loadPropuesta(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initEditarPropuestaPageDom(dependencies.root);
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
