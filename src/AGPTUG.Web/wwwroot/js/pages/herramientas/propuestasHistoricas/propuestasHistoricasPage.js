// ======================================================
// IMPORTACIONES
// ======================================================

import filterComponent from "./propuestasHistoricasFilterComponent.js";
import listComponent from "./propuestasHistoricasListComponent.js";
import paginationComponent from "../../../components/data/pagination.js";
import propuestasHistoricasService from "../../../services/herramientas/propuestasHistoricasService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./propuestasHistoricasDom.js";
import errors from "../../../infrastructure/errors.js";
import sorting from "../../../components/data/sorting.js";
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
    propuestasHistoricasService: options.propuestasHistoricasService ?? propuestasHistoricasService,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.currentPage = 1;
  context.state.pageSize = 10;
  context.state.search = "";
  context.state.requestId = 0;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    filterComponent.validateDom(dom.components.filterComponent) &&
    listComponent.validateDom(dom.components.listComponent) &&
    paginationComponent.validateDom(dom.components.paginationComponent);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadPropuestas = async (context) => {
  const currentRequest = ++context.state.requestId;
  try {
    listComponent.showLoading(context.components.listComponent, true);
    const result = await context.dependencies.propuestasHistoricasService.getAll({
      page: context.state.currentPage,
      pageSize: context.state.pageSize,
      search: context.state.search,
      orden: sorting.getDirection(context.sorting)
    });
    if (currentRequest !== context.state.requestId)
      return false;
    if (!paginationComponent.validateResult(result))
      throw errors.createClientError(new Error("Respuesta paginada inválida."));
    const lastPage = Math.max(1, result.totalPages);
    if (context.state.currentPage > lastPage) {
      context.state.currentPage = lastPage;
      return await loadPropuestas(context);
    }
    listComponent.renderPropuestas(context.components.listComponent, result.items);
    paginationComponent.renderPagination(context.components.paginationComponent, result, handlePageChange.bind(null, context));
  }
  catch (error) {
    if (currentRequest !== context.state.requestId)
      return { success: false, reason: "superseded" };
    return context.onError(error);
  }
  finally {
    if (currentRequest === context.state.requestId) {
      listComponent.showLoading(context.components.listComponent, false);
    }
  }
  return { success: true };
};

const handleSearch = async (context, value) => {
  context.state.search = value;
  context.state.currentPage = 1;
  return await loadPropuestas(context);
};

const handlePageSizeChange = async (context, value) => {
  context.state.pageSize = value;
  context.state.currentPage = 1;
  return await loadPropuestas(context);
};

const handlePageChange = async (context, page) => {
  context.state.currentPage = page;
  return await loadPropuestas(context);
};

const handleReset = async (context) => {
  sorting.reset(context.sorting);
  context.state.search = "";
  context.state.currentPage = 1;
  context.state.pageSize = 10;
  return await loadPropuestas(context);
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  filterComponent.initEvents(context.components.filterComponent, {
    onSearch: handleSearch.bind(null, context),
    onPageSizeChange: handlePageSizeChange.bind(null, context),
    onReset: handleReset.bind(null, context)
  });
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.filterComponent = filterComponent.init(context.dom.components.filterComponent, context.dependencies, context.onError);
  if (!context.components.filterComponent)
    return false;
  context.components.listComponent = listComponent.init(context.dom.components.listComponent, context.dependencies, context.onError);
  if (!context.components.listComponent)
    return false;
  context.components.paginationComponent = paginationComponent.init(context.dom.components.paginationComponent, context.dependencies, context.onError);
  if (!context.components.paginationComponent)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  context.sorting = sorting.initPage(context.dependencies.root, () => {
    context.state.currentPage = 1;
    return loadPropuestas(context);
  });
  if (!context.sorting) return false;
  initEvents(context);
  return await loadPropuestas(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initPropuestasHistoricasPageDom(dependencies.root);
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
