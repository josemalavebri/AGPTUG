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
  const search = context.dom.searchInput?.value.trim().toLowerCase() ?? "";
  const vigencia = context.dom.vigenciaFilter?.value ?? "";
  return pilotos.filter((piloto) => {
    const matchesSearch = piloto.titulo?.toLowerCase().includes(search) ||
      piloto.cicloInicio?.toLowerCase().includes(search);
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
    return await onFilter(...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleResetFiltersClick = async (context, onFilter) => {
  try {
    reset(context);
    return await onFilter?.();
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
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

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, filterPilotos, initEvents, validateDom };
