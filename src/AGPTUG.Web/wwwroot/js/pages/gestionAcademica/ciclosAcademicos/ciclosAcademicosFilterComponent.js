// ======================================================
// IMPORTACIONES
// ======================================================

import { normalizeSearchText } from "../../../utils/presentation/text.js";
import { renderOptions } from "../../../components/ui/forms/formControls.js";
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
  const search = normalizeSearchText(context.dom.searchInput?.value);
  const estado = context.dom.estadoFilter?.selectedOptions[0]?.textContent ?? "";
  const estadoId = context.dom.estadoFilter?.value ?? "";
  return ciclos.filter((ciclo) => {
    const matchesName = normalizeSearchText(ciclo.nombre).includes(search);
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
  const options = estados.map(({ id, nombre }) => ({ value: id, label: nombre }));
  return renderOptions(context.dom.estadoFilter, options, { placeholder: { label: "Todos los estados" } });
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

export default { init, renderEstados, filterCiclos, validateDom };
