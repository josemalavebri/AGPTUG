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

const filterUsers = (context, users = []) => {
  const search = getSearchTerm(context);
  if (!search)
    return users;
  return users.filter((user) => {
    const nombres = normalizeSearchText(user.nombres);
    const apellidos = normalizeSearchText(user.apellidos);
    const cedula = normalizeSearchText(user.cedula);
    const correo = normalizeSearchText(`${user.correoPersonal ?? ""} ${user.correoInstitucional ?? ""}`);
    const roles = user.roles
      ?.filter((role) => role.activo)
      .map((role) => normalizeSearchText(role.nombre))
      .join(" ") ?? "";
    return (nombres.includes(search) ||
      apellidos.includes(search) ||
      `${nombres} ${apellidos}`.includes(search) ||
      cedula.includes(search) ||
      correo.includes(search) ||
      roles.includes(search));
  });
};

const reset = (context, onFilter) => {
  if (context.dom.searchInput) {
    context.dom.searchInput.value = "";
  }
  onFilter();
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
    reset(context, onFilter);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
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

export default { init, filterUsers, initEvents, validateDom };
