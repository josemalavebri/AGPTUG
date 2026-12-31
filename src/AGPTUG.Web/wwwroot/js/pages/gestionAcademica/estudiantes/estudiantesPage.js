// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import estudiantesListComponent from "./estudiantesListComponent.js";
import estudianteFormComponent from "./estudianteFormComponent.js";
import estudiantesFilterComponent from "./estudiantesFilterComponent.js";
import sorting from "../../../components/data/sorting.js";
import estudianteService from "../../../services/gestionAcademica/estudianteService.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./estudiantesDom.js";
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
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set(), pendingDeletes: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.carreras = [
    { id: 1, nombre: "Sistemas" },
    { id: 2, nombre: "Software" },
  ];
  context.state.estudiantes = [];
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.createEstudianteButtonElement && dom.resetFiltersButtonElement && dom.appRoot) &&
    estudiantesListComponent.validateDom(dom.components.estudiantesListComponent) &&
    estudianteFormComponent.validateDom(dom.components.estudianteFormComponent) &&
    estudiantesFilterComponent.validateDom(dom.components.estudiantesFilterComponent);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const editEstudiante = async (context, id) => {
  try {
    const estudiante = await context.dependencies.estudianteService.getById(id);
    if (!estudiante) {
      return context.onError(errors.createClientError(new Error("No se pudo completar la operación.")));
    }
    estudianteFormComponent.openEdit(context.components.estudianteForm, estudiante);
  }
  catch (error) {
    return context.onError(error);
  }
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderEstudiantes = (context, data = context.state.estudiantes) => {
  pagination.render(context, data, estudiantesListComponent.render.bind(null, context.components.estudianteList));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadEstudiantes = async (context) => {
  try {
    estudiantesListComponent.renderLoading(context.components.estudianteList);
    const { current, value } = await sorting.latest(context.sorting,
      () => context.dependencies.estudianteService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    const estudiantes = value ?? [];
    if (!Array.isArray(estudiantes))
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    context.state.estudiantes = estudiantes;
    renderEstudiantes(context);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const createEstudiante = async (context) => {
  let reloaded = true;
  if (!estudianteFormComponent.validate(context.components.estudianteForm))
    return false;
  const request = estudianteFormComponent.getFormData(context.components.estudianteForm);
  estudianteFormComponent.setSubmitting(context.components.estudianteForm, true);
  try {
    await context.dependencies.estudianteService.create(request);
    estudianteFormComponent.close(context.components.estudianteForm);
    reloaded = (await loadEstudiantes(context))?.success !== false;
    await context.dependencies.alertUI.success("Estudiante registrado correctamente.");
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => estudianteFormComponent.showServerErrors(context.components.estudianteForm, error) });
  }
  finally {
    estudianteFormComponent.setSubmitting(context.components.estudianteForm, false);
  }
  return { success: true, reloaded };
};

const updateEstudiante = async (context) => {
  let reloaded = true;
  if (!estudianteFormComponent.validate(context.components.estudianteForm))
    return false;
  const id = estudianteFormComponent.getId(context.components.estudianteForm);
  if (!id)
    return false;
  const request = estudianteFormComponent.getFormData(context.components.estudianteForm);
  estudianteFormComponent.setSubmitting(context.components.estudianteForm, true);
  try {
    await context.dependencies.estudianteService.update(id, request);
    estudianteFormComponent.close(context.components.estudianteForm);
    reloaded = (await loadEstudiantes(context))?.success !== false;
    await context.dependencies.alertUI.success("Estudiante actualizado correctamente.");
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => estudianteFormComponent.showServerErrors(context.components.estudianteForm, error) });
  }
  finally {
    estudianteFormComponent.setSubmitting(context.components.estudianteForm, false);
  }
  return { success: true, reloaded };
};

const deleteEstudiante = async (context, id) => {
  if (context.state.pendingDeletes.has(`deleteEstudiante:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`deleteEstudiante:${id}`);
  try {
    let reloaded = true;
    const estudiante = context.state.estudiantes.find((item) => item.id === id);
    const confirmed = await context.dependencies.alertUI.confirm({ message: `¿Deseas eliminar a ${estudiante?.nombres ?? "este estudiante"}?` });
    if (!confirmed)
      return false;
    try {
      await context.dependencies.estudianteService.delete(id);
      reloaded = (await loadEstudiantes(context))?.success !== false;
      await context.dependencies.alertUI.success("Estudiante eliminado correctamente.");
    }
    catch (error) {
      return context.onError(error);
    }
    return { success: true, reloaded };
  }
  finally {
    context.state.pendingDeletes.delete(`deleteEstudiante:${id}`);
  }
};

const handleCreateEstudianteClick = async (context) => {
  try {
    estudianteFormComponent.openCreate(context.components.estudianteForm);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleResetFiltersClick = async (context) => {
  try {
    estudiantesFilterComponent.reset(context.components.estudianteFilter);
    renderEstudiantes(context);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleFormSubmit = async (context, event) => {
  if (context.state.pendingSubmissions.has("handleFormSubmit")) {
    event.preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormSubmit");
  try {
    event.preventDefault();
    if (estudianteFormComponent.getId(context.components.estudianteForm)) {
      return await updateEstudiante(context);
    }
    else {
      return await createEstudiante(context);
    }
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
  finally {
    context.state.pendingSubmissions.delete("handleFormSubmit");
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initCreateEstudianteButtonClickEvent = (context) => {
  context.dom.createEstudianteButtonElement.addEventListener("click", handleCreateEstudianteClick.bind(null, context));
  return true;
};

const initResetFiltersButtonClickEvent = (context) => {
  context.dom.resetFiltersButtonElement.addEventListener("click", handleResetFiltersClick.bind(null, context));
  return true;
};

const initFormSubmitEvent = (context) => {
  context.components.estudianteForm.dom.form.addEventListener("submit", handleFormSubmit.bind(null, context));
  return true;
};

const initEvents = (context) => {
  initCreateEstudianteButtonClickEvent(context);
  initResetFiltersButtonClickEvent(context);
  initFormSubmitEvent(context);
  estudiantesListComponent.initEvent(context.components.estudianteList, editEstudiante.bind(null, context), deleteEstudiante.bind(null, context));
  estudiantesFilterComponent.initEvent(context.components.estudianteFilter, () => context.state.estudiantes);
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.estudianteList = estudiantesListComponent.init(context.dom.components.estudiantesListComponent, context.dependencies, context.onError);
  if (!context.components.estudianteList)
    return false;
  context.components.estudianteForm = estudianteFormComponent.init(context.dom.components.estudianteFormComponent, context.dependencies, context.onError);
  if (!context.components.estudianteForm)
    return false;
  context.components.estudianteFilter = estudiantesFilterComponent.init(context.dom.components.estudiantesFilterComponent, context.dependencies, context.onError, renderEstudiantes.bind(null, context));
  if (!context.components.estudianteFilter)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  estudianteFormComponent.setCarreras(context.components.estudianteForm, context.state.carreras);
  context.sorting = sorting.initPage(context.dependencies.root, loadEstudiantes.bind(null, context), "#resetFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  return await loadEstudiantes(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initEstudiantesPageDom(dependencies.root);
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
