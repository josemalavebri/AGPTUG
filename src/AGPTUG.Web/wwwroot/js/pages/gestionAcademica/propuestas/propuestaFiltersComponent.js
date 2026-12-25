// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError, options = {}) => {
  return { dom, dependencies, onError, options, state: {}, components: {} };
};

const createOptions = ({ onChange } = {}) => {
  return { onChange };
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.searchInput && dom.vigenciaFilter && dom.resetFiltersButton);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getFilters = (context) => {
  return {
    buscar: context.dom.searchInput.value.trim().toLowerCase(),
    vigente: context.dom.vigenciaFilter.value
  };
};

const notifyChanges = (context) => {
  context.options.onChange?.(getFilters(context));
  return true;
};

const clearFilters = (context) => {
  context.dom.searchInput.value = "";
  context.dom.vigenciaFilter.value = "";
  notifyChanges(context);
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleSearchInput = async (context, ...args) => {
  try {
    return await notifyChanges(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleResetFiltersClick = async (context, ...args) => {
  try {
    return await clearFilters(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initSearchInputEvent = (context) => {
  context.dom.searchInput.addEventListener("input", handleSearchInput.bind(null, context));
  return true;
};

const initVigenciaFilterChangeEvent = (context) => {
  context.dom.vigenciaFilter.addEventListener("change", handleSearchInput.bind(null, context));
  return true;
};

const initResetFiltersButtonClickEvent = (context) => {
  context.dom.resetFiltersButton.addEventListener("click", handleResetFiltersClick.bind(null, context));
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeComponent = (context) => {
  if (!context.dom.searchInput || !context.dom.vigenciaFilter || !context.dom.resetFiltersButton) {
    return null;
  }
  initSearchInputEvent(context);
  initVigenciaFilterChangeEvent(context);
  initResetFiltersButtonClickEvent(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, options = {}) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError, createOptions(options));
  if (!initializeComponent(context))
    return null;
  return context;
};

export default { init, getFilters, clearFilters, validateDom };
