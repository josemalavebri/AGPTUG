// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import pilotoFilter from "./pilotosFilterComponent.js";
import sorting from "../../../components/data/sorting.js";
import pilotoList from "./pilotosListComponent.js";
import pilotoDetail from "./pilotoDetailComponent.js";
import pilotoService from "../../../services/gestionAcademica/pilotoService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./pilotosDom.js";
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
    pilotoService: options.pilotoService ?? pilotoService,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.pilotos = [];
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    pilotoFilter.validateDom(dom.components.pilotoFilter) &&
    pilotoList.validateDom(dom.components.pilotoList) &&
    pilotoDetail.validateDom(dom.components.pilotoDetail);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderPilotos = (context) => {
  const filteredPilotos = pilotoFilter.filterPilotos(context.components.pilotoFilter, context.state.pilotos);
  pagination.render(context, filteredPilotos, pilotoList.renderPilotos.bind(null, context.components.pilotoList));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadPilotos = async (context) => {
  const { current, value: pilotos } = await sorting.latest(context.sorting,
    () => context.dependencies.pilotoService.getAll({ orden: sorting.getDirection(context.sorting) }));
  if (!current) return { success: false, reason: "superseded" };
  if (!Array.isArray(pilotos))
    throw errors.createClientError(new Error("La respuesta del listado no es válida."));
  context.state.pilotos = pilotos;
  renderPilotos(context);
  return { success: true };
};

const handleDetail = async (context, id) => {
  try {
    const piloto = await context.dependencies.pilotoService.getDetail(id);
    pilotoDetail.open(context.components.pilotoDetail, piloto);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  pilotoFilter.initEvents(context.components.pilotoFilter, renderPilotos.bind(null, context));
  pilotoList.initEvent(context.components.pilotoList, {
    onDetail: handleDetail.bind(null, context)
  });
  pilotoDetail.initializeModal(context.components.pilotoDetail);
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.pilotoFilter = pilotoFilter.init(context.dom.components.pilotoFilter, context.dependencies, context.onError);
  if (!context.components.pilotoFilter)
    return false;
  context.components.pilotoList = pilotoList.init(context.dom.components.pilotoList, context.dependencies, context.onError);
  if (!context.components.pilotoList)
    return false;
  context.components.pilotoDetail = pilotoDetail.init(context.dom.components.pilotoDetail, context.dependencies, context.onError);
  if (!context.components.pilotoDetail)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  context.sorting = sorting.initPage(context.dependencies.root, () => loadPilotos(context).catch(context.onError), "#resetFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  return await loadPilotos(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initPilotosPageDom(dependencies.root);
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
