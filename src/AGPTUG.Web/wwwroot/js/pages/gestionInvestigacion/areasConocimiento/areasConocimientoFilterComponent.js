// ======================================================
// IMPORTACIONES
// ======================================================

import { normalizeSearchText } from "../../../utils/presentation/text.js";
import errors from "../../../infrastructure/errors.js";

// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom.searchInput && dom.resetFiltersButton);
};

// ======================================================
// HELPERS INTERNOS
// ======================================================

const filterAreas = (context, areas) => {
  const search = normalizeSearchText(context.dom.searchInput.value.trim());
  return areas.filter((area) => normalizeSearchText(area.nombre).includes(search));
};

// ======================================================
// RENDERIZADO
// ======================================================

const renderResetFilters = (context) => {
  context.dom.searchInput.value = "";
};

// ======================================================
// EVENTOS
// ======================================================

const handleFilter = async (context) => {
  try {
    await context.onFilter();
    return true;
  } catch (error) {
    const result = context.onError(errors.createClientError(error));
    return result;
  }
};

const handleResetFilters = async (context) => {
  try {
    renderResetFilters(context);
    await context.onFilter();
    return true;
  } catch (error) {
    const result = context.onError(errors.createClientError(error));
    return result;
  }
};

const initSearchEvent = (context) => {
  context.dom.searchInput.addEventListener("input", handleFilter.bind(null, context));
  return true;
};

const initResetEvent = (context) => {
  context.dom.resetFiltersButton.addEventListener("click", handleResetFilters.bind(null, context));
  return true;
};

const initEvents = (context) => {
  const searchReady = initSearchEvent(context);
  const resetReady = initResetEvent(context);
  return searchReady && resetReady;
};

// ======================================================
// INICIALIZACIÓN DEL COMPONENTE
// ======================================================

const createContext = (dom, onFilter, onError) => {
  return { dom, onFilter, onError };
};

const init = (dom, _dependencies, onError, onFilter) => {
  if (!validateDom(dom)) return null;
  if (typeof onError !== "function") return null;

  const context = createContext(dom, onFilter, onError);
  if (!initEvents(context)) return null;

  return context;
};

export default { init, filterAreas };
