// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import { normalizeSearchText } from "../../../utils/presentation/text.js";
import revisorTable from "./revisoresTableComponent.js";
import revisorSummary from "./revisorSummaryComponent.js";
import revisorDetail from "./revisorDetailComponent.js";
import revisorService from "../../../services/revisionAcademica/revisorService.js";
import pageDom from "./revisoresDom.js";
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
    revisorService: options.revisorService ?? revisorService
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.revisores = [];
  context.state.detailModal = null;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot && dom.revisorSearchElement && dom.revisorCargaFilterElement && dom.revisoresTableBodyElement && dom.retryRevisoresElement && dom.revisorDetailModalElement) &&
    revisorTable.validateDom(dom.components.revisorTable) &&
    revisorSummary.validateDom(dom.components.revisorSummary) &&
    revisorDetail.validateDom(dom.components.revisorDetail);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const filterRevisores = (context) => {
  const search = normalizeSearchText(context.dom.revisorSearchElement.value);
  const carga = context.dom.revisorCargaFilterElement.value;
  return context.state.revisores.filter((revisor) => {
    const matchesSearch = [
      revisor.nombreCompleto,
      revisor.cedula,
      revisor.correo,
    ].some((value) => normalizeSearchText(value).includes(search));
    const matchesCarga = (() => {
      switch (carga) {
        case "pendientes": return revisor.revisionesPendientes > 0;
        case "proceso": return revisor.revisionesEnProceso > 0;
        case "finalizadas": return revisor.revisionesFinalizadas > 0;
        default: return true;
      }
    })();
    return matchesSearch && matchesCarga;
  });
};

const showRevisorDetail = async (context, id) => {
  revisorDetail.renderLoading(context.components.revisorDetail);
  context.state.detailModal.show();
  try {
    const revisor = await context.dependencies.revisorService.getById(id);
    if (!revisor) {
      throw new Error("No se encontró el revisor solicitado.");
    }
    revisorDetail.render(context.components.revisorDetail, revisor);
    return { success: true };
  }
  catch (error) {
    return context.onError(error);
  }
};

const initializeModal = (context) => {
  context.state.detailModal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.revisorDetailModalElement);
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderRevisores = (context) => {
  const filteredRevisores = filterRevisores(context);
  pagination.render(context, filteredRevisores, revisorTable.render.bind(null, context.components.revisorTable));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadRevisores = async (context) => {
  revisorTable.renderLoading(context.components.revisorTable);
  try {
    const { current, value: revisores } = await sorting.latest(context.sorting,
      () => context.dependencies.revisorService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(revisores))
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    context.state.revisores = revisores;
    revisorSummary.render(context.components.revisorSummary, context.state.revisores);
    renderRevisores(context);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleTableClick = (context, event) => {
  const button = event.target.closest('[data-action="view-detail"]');
  if (!button)
    return false;
  const id = Number(button.dataset.revisorId);
  if (!Number.isInteger(id) || id <= 0)
    return false;
  showRevisorDetail(context, id);
  return true;
};

const handleSearchInput = async (context, ...args) => {
  try {
    return await renderRevisores(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleTableBodyClick = async (context, ...args) => {
  try {
    return await handleTableClick(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleRetryClick = async (context, ...args) => {
  try {
    return await loadRevisores(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  initSearchInputEvent(context);
  initCargaFilterChangeEvent(context);
  initTableBodyClickEvent(context);
  initRetryButtonClickEvent(context);
  return true;
};

const initSearchInputEvent = (context) => {
  context.dom.revisorSearchElement.addEventListener("input", handleSearchInput.bind(null, context));
  return true;
};

const initCargaFilterChangeEvent = (context) => {
  context.dom.revisorCargaFilterElement.addEventListener("change", handleSearchInput.bind(null, context));
  return true;
};

const initTableBodyClickEvent = (context) => {
  context.dom.revisoresTableBodyElement.addEventListener("click", handleTableBodyClick.bind(null, context));
  return true;
};

const initRetryButtonClickEvent = (context) => {
  context.dom.retryRevisoresElement.addEventListener("click", handleRetryClick.bind(null, context));
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.revisorTable = revisorTable.init(context.dom.components.revisorTable, context.dependencies, context.onError);
  if (!context.components.revisorTable)
    return false;
  context.components.revisorSummary = revisorSummary.init(context.dom.components.revisorSummary, context.dependencies, context.onError);
  if (!context.components.revisorSummary)
    return false;
  context.components.revisorDetail = revisorDetail.init(context.dom.components.revisorDetail, context.dependencies, context.onError);
  if (!context.components.revisorDetail)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initializeModal(context);
  context.sorting = sorting.initPage(context.dependencies.root, loadRevisores.bind(null, context));
  if (!context.sorting) return false;
  initEvents(context);
  return await loadRevisores(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initRevisoresPageDom(dependencies.root);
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
