// ======================================================
// IMPORTACIONES
// ======================================================

import { normalizeSearchText } from "../../../utils/presentation/text.js";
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
  return Boolean(dom && dom.vigenciaFilter && dom.searchInput);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const filterPilotos = (context, pilotos = []) => {
  const search = normalizeSearchText(context.dom.searchInput?.value);
  const vigencia = context.dom.vigenciaFilter?.value ?? "";
  return pilotos.filter((piloto) => {
    const matchesSearch = normalizeSearchText(piloto.titulo).includes(search) ||
      normalizeSearchText(piloto.cicloInicio).includes(search);
    const matchesVigencia = !vigencia || piloto.estadoVigencia === vigencia;
    return matchesSearch && matchesVigencia;
  });
};

const reset = (context) => {
  if (context.dom.searchInput)
    context.dom.searchInput.value = "";
  if (context.dom.vigenciaFilter)
    context.dom.vigenciaFilter.value = "";
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleSearchInput = async (context, onFilter, ...args) => {
  try {
    const result = await onFilter(...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleResetFiltersClick = async (context, onFilter) => {
  try {
    reset(context);
    const result = await onFilter?.();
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

const initEvents = (context, onFilter) => {
  initSearchInputEvent(context, onFilter);
  initVigenciaFilterChangeEvent(context, onFilter);
  initResetFiltersButtonClickEvent(context, onFilter);
  return true;
};

const initSearchInputEvent = (context, onFilter) => {
  context.dom.searchInput?.addEventListener("input", handleSearchInput.bind(null, context, onFilter));
  return true;
};

const initVigenciaFilterChangeEvent = (context, onFilter) => {
  context.dom.vigenciaFilter?.addEventListener("change", handleSearchInput.bind(null, context, onFilter));
  return true;
};

const initResetFiltersButtonClickEvent = (context, onFilter) => {
  context.dom.resetFiltersButton?.addEventListener("click", handleResetFiltersClick.bind(null, context, onFilter));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, onFilter) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initEvents(context, onFilter);
  return context;
};

export default { init, filterPilotos, validateDom };
