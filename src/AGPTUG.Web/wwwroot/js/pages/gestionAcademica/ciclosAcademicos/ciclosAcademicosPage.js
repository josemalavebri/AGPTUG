// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import cicloFilter from "./ciclosAcademicosFilterComponent.js";
import sorting from "../../../components/data/sorting.js";
import cicloList from "./ciclosAcademicosListComponent.js";
import cicloForm from "./cicloAcademicoFormComponent.js";
import cicloAcademicoService from "../../../services/gestionAcademica/cicloAcademicoService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import emptyStateUI from "../../../components/ui/feedback/emptyState.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./ciclosAcademicosDom.js";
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
    cicloAcademicoService: options.cicloAcademicoService ?? cicloAcademicoService,
    alertUI: options.alertUI ?? alertUI,
    emptyStateUI: options.emptyStateUI ?? emptyStateUI,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingDeletes: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.ciclos = [];
  context.state.estados = [];
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.createCicloButton && dom.appRoot) &&
    cicloFilter.validateDom(dom.components.cicloFilter) &&
    cicloList.validateDom(dom.components.cicloList) &&
    cicloForm.validateDom(dom.components.cicloForm);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderCiclos = (context) => {
  const filteredCiclos = cicloFilter.filterCiclos(context.components.cicloFilter, context.state.ciclos);
  pagination.render(context, filteredCiclos, cicloList.renderCiclos.bind(null, context.components.cicloList));
};


// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadCiclos = async (context) => {
  try {
    const { current, value: ciclos } = await sorting.latest(context.sorting,
      () => context.dependencies.cicloAcademicoService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(ciclos))
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    context.state.ciclos = ciclos;
    renderCiclos(context);
    return { success: true };
  }
  catch (error) {
    return context.onError(error);
  }
};

const loadEstados = async (context) => {
  const estados = await context.dependencies.cicloAcademicoService.getEstados();
  if (!Array.isArray(estados))
    throw errors.createClientError(new Error("La respuesta del listado no es válida."));
  context.state.estados = estados;
  cicloFilter.renderEstados(context.components.cicloFilter, context.state.estados);
  return { success: true };
};

const handleCreate = (context) => {
  cicloForm.openCreate(context.components.cicloForm, context.state.estados);
  return true;
};

const handleEdit = async (context, id) => {
  try {
    const ciclo = await context.dependencies.cicloAcademicoService.getById(id);
    cicloForm.openEdit(context.components.cicloForm, ciclo, context.state.estados);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleDelete = async (context, id) => {
  if (context.state.pendingDeletes.has(`handleDelete:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`handleDelete:${id}`);
  try {
    let reloaded = true;
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Eliminar ciclo académico",
      message: "¿Está seguro de eliminar este ciclo académico? " + "Si tiene propuestas asociadas, la eliminación no estará permitida. " + "Si es el ciclo vigente, se recomienda cerrarlo en lugar de eliminarlo.",
      confirmText: "Sí, eliminar",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    try {
      await context.dependencies.cicloAcademicoService.delete(id);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.DELETE);
      reloaded = (await loadCiclos(context))?.success !== false;
    }
    catch (error) {
      return context.onError(error);
    }
    return { success: true, reloaded };
  }
  finally {
    context.state.pendingDeletes.delete(`handleDelete:${id}`);
  }
};

const handleSubmit = async (context, { id, request }) => {
  let reloaded = true;
  cicloForm.setLoading(context.components.cicloForm, true);
  try {
    if (id) {
      await context.dependencies.cicloAcademicoService.update(id, request);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.UPDATE);
    }
    else {
      await context.dependencies.cicloAcademicoService.create(request);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.SAVE);
    }
    cicloForm.close(context.components.cicloForm);
    reloaded = (await loadCiclos(context))?.success !== false;
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => cicloForm.showServerErrors(context.components.cicloForm, error) });
  }
  finally {
    cicloForm.setLoading(context.components.cicloForm, false);
  }
  return { success: true, reloaded };
};

const handleCreateCicloClick = async (context, ...args) => {
  try {
    return await handleCreate(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  cicloFilter.initEvents(context.components.cicloFilter, renderCiclos.bind(null, context));
  cicloList.initEvent(context.components.cicloList, {
    onEdit: handleEdit.bind(null, context),
    onDelete: handleDelete.bind(null, context)
  });
  cicloForm.initEvents(context.components.cicloForm, handleSubmit.bind(null, context));
  initCreateCicloButtonClickEvent(context);
  return true;
};

const initCreateCicloButtonClickEvent = (context) => {
  context.dom.createCicloButton?.addEventListener("click", handleCreateCicloClick.bind(null, context));
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.cicloFilter = cicloFilter.init(context.dom.components.cicloFilter, context.dependencies, context.onError);
  if (!context.components.cicloFilter)
    return false;
  context.components.cicloList = cicloList.init(context.dom.components.cicloList, context.dependencies, context.onError);
  if (!context.components.cicloList)
    return false;
  context.components.cicloForm = cicloForm.init(context.dom.components.cicloForm, context.dependencies, context.onError);
  if (!context.components.cicloForm)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  context.sorting = sorting.initPage(context.dependencies.root, loadCiclos.bind(null, context), "#resetFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  await loadEstados(context);
  return await loadCiclos(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initCiclosAcademicosPageDom(dependencies.root);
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
