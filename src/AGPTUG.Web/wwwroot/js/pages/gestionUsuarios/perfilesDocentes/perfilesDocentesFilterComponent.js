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
  return Boolean(dom && dom.searchInput);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSearchTerm = (context) => {
  return context.dom.searchInput?.value.trim().toLowerCase() ?? "";
};

const filterPerfilesDocentes = (context, perfiles = []) => {
  const search = getSearchTerm(context);
  if (!search)
    return perfiles;
  return perfiles.filter((perfil) => {
    const nombres = perfil.nombres?.toLowerCase() ?? "";
    const apellidos = perfil.apellidos?.toLowerCase() ?? "";
    const cedula = perfil.cedula?.toLowerCase() ?? "";
    const tituloTercerNivel = perfil.tituloTercerNivel?.toLowerCase() ?? "";
    const tituloCuartoNivel = perfil.tituloCuartoNivel?.toLowerCase() ?? "";
    const tipoTrabajo = perfil.tipoTrabajoTitulacion?.toLowerCase() ?? "";
    return (nombres.includes(search) ||
      apellidos.includes(search) ||
      `${nombres} ${apellidos}`.includes(search) ||
      cedula.includes(search) ||
      tituloTercerNivel.includes(search) ||
      tituloCuartoNivel.includes(search) ||
      tipoTrabajo.includes(search));
  });
};

const reset = (context, onFilter) => {
  if (context.dom.searchInput) {
    context.dom.searchInput.value = "";
  }
  onFilter?.();
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleDebouncedFilter = async (context, onFilter, ...args) => {
  try {
    return await onFilter(...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleSearchInput = async (context, debouncedFilter, ...args) => {
  try {
    return await debouncedFilter(...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleResetFiltersClick = async (context, onFilter) => {
  try {
    reset(context, onFilter);
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context, onFilter) => {
  const debouncedFilter = context.dependencies.debounce(handleDebouncedFilter.bind(null, context, onFilter), 300);
  initSearchInputEvent(context, debouncedFilter);
  initResetFiltersButtonClickEvent(context, onFilter);
  return true;
};

const initSearchInputEvent = (context, debouncedFilter) => {
  context.dom.searchInput?.addEventListener("input", handleSearchInput.bind(null, context, debouncedFilter));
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

export default { init, filterPerfilesDocentes, initEvents, validateDom };
