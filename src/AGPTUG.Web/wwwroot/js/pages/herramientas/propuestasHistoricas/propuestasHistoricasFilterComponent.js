// ======================================================
// IMPORTACIONES
// ======================================================

import debounce from "../../../utils/interaction/debounce.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.searchInput && dom.pageSizeSelect && dom.resetFiltersButton);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSearch = (context) => {
  return context.dom.searchInput.value.trim();
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleSearchTimeout = async (context, onSearch) => {
  try {
    const result = await onSearch(context.dom.searchInput.value.trim());
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handlePageSizeSelectChange = async (context, onPageSizeChange) => {
  try {
    const result = await onPageSizeChange(Number(context.dom.pageSizeSelect.value));
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleResetFiltersClick = async (context, onReset, scheduleSearch) => {
  try {
    scheduleSearch.cancel();
    context.dom.searchInput.value = "";
    context.dom.pageSizeSelect.value = "10";
    const result = await onReset();
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context, { onSearch, onPageSizeChange, onReset }) => {
  const scheduleSearch = debounce(handleSearchTimeout.bind(null, context, onSearch), 350);
  initSearchInputEvent(context, scheduleSearch);
  initPageSizeSelectChangeEvent(context, onPageSizeChange);
  initResetFiltersButtonClickEvent(context, onReset, scheduleSearch);
  return true;
};

const initSearchInputEvent = (context, scheduleSearch) => {
  context.dom.searchInput.addEventListener("input", scheduleSearch);
  return true;
};

const initPageSizeSelectChangeEvent = (context, onPageSizeChange) => {
  context.dom.pageSizeSelect.addEventListener("change", handlePageSizeSelectChange.bind(null, context, onPageSizeChange));
  return true;
};

const initResetFiltersButtonClickEvent = (context, onReset, scheduleSearch) => {
  context.dom.resetFiltersButton.addEventListener("click", handleResetFiltersClick.bind(null, context, onReset, scheduleSearch));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, options) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initEvents(context, options);
  return context;
};

export default { init, getSearch, validateDom };
