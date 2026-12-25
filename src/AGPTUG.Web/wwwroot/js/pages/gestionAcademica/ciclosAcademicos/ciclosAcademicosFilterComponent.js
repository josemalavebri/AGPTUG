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

const filterCiclos = (context, ciclos = []) => {
  const search = context.dom.searchInput?.value.trim().toLowerCase() ?? "";
  const estado = context.dom.estadoFilter?.selectedOptions[0]?.textContent ?? "";
  const estadoId = context.dom.estadoFilter?.value ?? "";
  return ciclos.filter((ciclo) => {
    const matchesName = ciclo.nombre?.toLowerCase().includes(search);
    const matchesEstado = !estadoId || ciclo.estadoCiclo === estado;
    return matchesName && matchesEstado;
  });
};

const reset = (context) => {
  if (context.dom.searchInput)
    context.dom.searchInput.value = "";
  if (context.dom.estadoFilter)
    context.dom.estadoFilter.value = "";
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderEstados = (context, estados = []) => {
  if (!context.dom.estadoFilter)
    return;
  context.dom.estadoFilter.replaceChildren();
  const defaultOption = context.dependencies.root.createElement("option");
  defaultOption.value = "";
  defaultOption.textContent = "Todos los estados";
  context.dom.estadoFilter.appendChild(defaultOption);
  estados.forEach((estado) => {
    const option = context.dependencies.root.createElement("option");
    option.value = estado.id;
    option.textContent = estado.nombre;
    context.dom.estadoFilter.appendChild(option);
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

export default { init, renderEstados, filterCiclos, initEvents, validateDom };
