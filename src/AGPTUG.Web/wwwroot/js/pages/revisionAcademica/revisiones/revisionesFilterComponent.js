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
  return Boolean(dom && dom.estadoFilter && dom.searchInput);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const filterRevisions = (context, revisiones) => {
  const search = context.dom.searchInput?.value.trim().toLowerCase() ?? "";
  const estado = context.dom.estadoFilter?.value ?? "";
  return revisiones.filter((revision) => {
    const titulo = (revision.titulo ?? "").toLowerCase();
    const estudiantes = (revision.estudiantes ?? [])
      .map((estudiante) => `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`)
      .join(" ")
      .toLowerCase();
    const matchesSearch = titulo.includes(search) || estudiantes.includes(search);
    const matchesEstado = !estado ||
      revision.estadoRevision === estado ||
      revision.estadoAsignacion === estado;
    return matchesSearch && matchesEstado;
  });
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
    if (context.dom.searchInput)
      context.dom.searchInput.value = "";
    if (context.dom.estadoFilter)
      context.dom.estadoFilter.value = "";
    return await onFilter();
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
  initEstadoFilterChangeEvent(context, onFilter);
  initResetFiltersButtonClickEvent(context, onFilter);
  return true;
};

const initSearchInputEvent = (context, onFilter) => {
  context.dom.searchInput?.addEventListener("input", handleSearchInput.bind(null, context, onFilter));
  return true;
};

const initEstadoFilterChangeEvent = (context, onFilter) => {
  context.dom.estadoFilter?.addEventListener("change", handleSearchInput.bind(null, context, onFilter));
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

export default { init, filterRevisions, initEvents, validateDom };
