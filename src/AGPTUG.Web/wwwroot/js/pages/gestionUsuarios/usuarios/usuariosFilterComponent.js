// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../../infrastructure/errors.js";
import sorting from "../../../components/data/sorting.js";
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
  return Boolean(dom?.searchInput && dom.resetFiltersButton && dom.perfilDocenteSelect &&
    dom.rolSelect && dom.pageSizeSelect && sorting.validateDom(dom));
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getQuery = (context, page = 1) => {
  const query = { ordenFechaCreacion: sorting.getOrder(context.components.sorting) === "antiguo" ? "Asc" : "Desc" };
  const buscar = context.dom.searchInput.value.trim();
  if (buscar) query.buscar = buscar;
  if (context.dom.perfilDocenteSelect.value) query.tienePerfilDocente = context.dom.perfilDocenteSelect.value;
  if (context.dom.rolSelect.value) query.rolId = context.dom.rolSelect.value;
  if (page !== 1) query.page = page;
  if (context.dom.pageSizeSelect.value !== "10") query.pageSize = Number(context.dom.pageSizeSelect.value);
  return query;
};

const renderRoles = (context, roles) => {
  if (!Array.isArray(roles))
    throw new Error("La respuesta de roles no es válida.");
  for (const rol of roles) {
    const option = context.dependencies.root.createElement("option");
    option.value = String(rol.id);
    option.textContent = rol.nombre;
    context.dom.rolSelect.appendChild(option);
  }
};

const reset = (context, onFilter) => {
  if (context.dom.searchInput) {
    context.dom.searchInput.value = "";
  }
  sorting.reset(context.components.sorting);
  context.dom.perfilDocenteSelect.value = "";
  context.dom.rolSelect.value = "";
  context.dom.pageSizeSelect.value = "10";
  return onFilter();
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleDebouncedFilter = async (context, onFilter, ...args) => {
  try {
    return await onFilter(...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleSearchInput = async (context, debouncedFilter, ...args) => {
  try {
    return await debouncedFilter(...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleResetFiltersClick = async (context, onFilter) => {
  try {
    return await reset(context, onFilter);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context, onFilter, onReset = onFilter) => {
  const debouncedFilter = context.dependencies.debounce(handleDebouncedFilter.bind(null, context, onFilter), 300);
  initSearchInputEvent(context, debouncedFilter);
  context.dom.perfilDocenteSelect.addEventListener("change", onFilter);
  context.dom.rolSelect.addEventListener("change", onFilter);
  context.dom.pageSizeSelect.addEventListener("change", onFilter);
  initResetFiltersButtonClickEvent(context, (...args) => {
    debouncedFilter.cancel?.();
    return onReset(...args);
  });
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

const init = (dom, dependencies, onError, onSortChange) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  dom.pageSizeSelect.value = "10";
  dom.perfilDocenteSelect.value = "";
  dom.rolSelect.value = "";
  context.components.sorting = sorting.init(dom, onSortChange);
  if (!context.components.sorting)
    return null;
  return context;
};

export default { init, initEvents, validateDom, getQuery, renderRoles };
