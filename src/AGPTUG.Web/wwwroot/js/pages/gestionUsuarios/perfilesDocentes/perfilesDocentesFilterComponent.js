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
  return Boolean(dom && dom.searchInput);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSearchTerm = (context) => {
  return normalizeSearchText(context.dom.searchInput?.value);
};

const filterPerfilesDocentes = (context, perfiles = []) => {
  const search = getSearchTerm(context);
  if (!search)
    return perfiles;
  return perfiles.filter((perfil) => {
    const nombres = normalizeSearchText(perfil.nombres);
    const apellidos = normalizeSearchText(perfil.apellidos);
    const cedula = normalizeSearchText(perfil.cedula);
    const tituloTercerNivel = normalizeSearchText(perfil.tituloTercerNivel);
    const tituloCuartoNivel = normalizeSearchText(perfil.tituloCuartoNivel);
    const tipoTrabajo = normalizeSearchText(perfil.tipoTrabajoTitulacion);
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
    const result = await onFilter(...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleSearchInput = async (context, debouncedFilter, ...args) => {
  try {
    const result = await debouncedFilter(...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleResetFiltersClick = async (context, onFilter) => {
  try {
    reset(context, onFilter);
    return true;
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

export default { init, filterPerfilesDocentes, validateDom };
