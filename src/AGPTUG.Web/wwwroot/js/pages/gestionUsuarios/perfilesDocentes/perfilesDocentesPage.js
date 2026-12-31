// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import perfilDocenteFilter from "./perfilesDocentesFilterComponent.js";
import sorting from "../../../components/data/sorting.js";
import perfilDocenteList from "./perfilesDocentesListComponent.js";
import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import debounce from "../../../utils/interaction/debounce.js";
import emptyStateUI from "../../../components/ui/feedback/emptyState.js";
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
    alertUI: options.alertUI ?? alertUI,
    debounce: options.debounce ?? debounce,
    emptyStateUI: options.emptyStateUI ?? emptyStateUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingDeletes: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.perfilesDocentes = [];
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    perfilDocenteFilter.validateDom(dom.components.perfilDocenteFilter) &&
    perfilDocenteList.validateDom(dom.components.perfilDocenteList);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderPerfilesDocentes = (context) => {
  const filteredPerfiles = perfilDocenteFilter.filterPerfilesDocentes(context.components.perfilDocenteFilter, context.state.perfilesDocentes);
  pagination.render(context, filteredPerfiles, perfilDocenteList.renderPerfilesDocentes.bind(null, context.components.perfilDocenteList));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadPerfilesDocentes = async (context) => {
  try {
    const { current, value: perfilesDocentes } = await sorting.latest(context.sorting,
      () => context.dependencies.perfilDocenteService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(perfilesDocentes))
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    context.state.perfilesDocentes = perfilesDocentes;
    renderPerfilesDocentes(context);
    return { success: true };
  }
  catch (error) {
    return context.onError(error);
  }
};

const handleEdit = (context, id) => {
  context.dependencies.browser.location.href = `/PerfilDocente/Editar/${id}`;
  return true;
};

const handleDelete = async (context, id) => {
  if (context.state.pendingDeletes.has(`handleDelete:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`handleDelete:${id}`);
  try {
    let reloaded = true;
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Desactivar perfil docente",
      message: "¿Deseas desactivar este perfil docente?",
      confirmText: "Sí, desactivar",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    try {
      await context.dependencies.perfilDocenteService.delete(id);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.DELETE);
      reloaded = (await loadPerfilesDocentes(context))?.success !== false;
    }
    catch (error) {
      if (error?.status === 409) {
        await context.dependencies.alertUI.error("No se puede desactivar el perfil docente porque tiene asignaciones de revisión vigentes.");
        return { success: false, reason: "conflict" };
      }
      return context.onError(error);
    }
    return { success: true, reloaded };
  }
  finally {
    context.state.pendingDeletes.delete(`handleDelete:${id}`);
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  perfilDocenteFilter.initEvents(context.components.perfilDocenteFilter, renderPerfilesDocentes.bind(null, context));
  perfilDocenteList.initEvent(context.components.perfilDocenteList, {
    onEdit: handleEdit.bind(null, context),
    onDelete: handleDelete.bind(null, context)
  });
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.perfilDocenteFilter = perfilDocenteFilter.init(context.dom.components.perfilDocenteFilter, context.dependencies, context.onError);
  if (!context.components.perfilDocenteFilter)
    return false;
  context.components.perfilDocenteList = perfilDocenteList.init(context.dom.components.perfilDocenteList, context.dependencies, context.onError);
  if (!context.components.perfilDocenteList)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  context.sorting = sorting.initPage(context.dependencies.root, loadPerfilesDocentes.bind(null, context), "#resetFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  return await loadPerfilesDocentes(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initPerfilesDocentesPageDom(dependencies.root);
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
