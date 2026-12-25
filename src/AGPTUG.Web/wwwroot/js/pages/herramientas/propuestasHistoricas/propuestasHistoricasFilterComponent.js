// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.debounceTimer = null;
  return true;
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
    return await onSearch(context.dom.searchInput.value.trim());
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleSearchInput = async (context, onSearch) => {
  try {
    clearTimeout(context.state.debounceTimer);
    context.state.debounceTimer = setTimeout(handleSearchTimeout.bind(null, context, onSearch), 350);
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handlePageSizeSelectChange = async (context, onPageSizeChange) => {
  try {
    return await onPageSizeChange(Number(context.dom.pageSizeSelect.value));
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleResetFiltersClick = async (context, onReset) => {
  try {
    context.dom.searchInput.value = "";
    context.dom.pageSizeSelect.value = "10";
    return await onReset();
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context, { onSearch, onPageSizeChange, onReset }) => {
  initSearchInputEvent(context, onSearch);
  initPageSizeSelectChangeEvent(context, onPageSizeChange);
  initResetFiltersButtonClickEvent(context, onReset);
  return true;
};

const initSearchInputEvent = (context, onSearch) => {
  context.dom.searchInput.addEventListener("input", handleSearchInput.bind(null, context, onSearch));
  return true;
};

const initPageSizeSelectChangeEvent = (context, onPageSizeChange) => {
  context.dom.pageSizeSelect.addEventListener("change", handlePageSizeSelectChange.bind(null, context, onPageSizeChange));
  return true;
};

const initResetFiltersButtonClickEvent = (context, onReset) => {
  context.dom.resetFiltersButton.addEventListener("click", handleResetFiltersClick.bind(null, context, onReset));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  return context;
};

export default { init, initEvents, getSearch, validateDom };
