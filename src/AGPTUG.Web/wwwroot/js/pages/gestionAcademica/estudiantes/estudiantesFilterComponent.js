// ======================================================
// IMPORTACIONES
// ======================================================

import { normalizeSearchText } from "../../../utils/presentation/text.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError, options = {}) => {
  return { dom, dependencies, onError, options, state: {}, components: {} };
};

const createOptions = (onFilter) => {
  return { onFilter };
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

const filter = (context, estudiantes, search) => {
  const term = normalizeSearchText(search, { ignoreAccents: true });
  if (!term)
    return estudiantes;
  return estudiantes.filter((estudiante) => {
    const searchableText = normalizeSearchText([
      estudiante.cedula,
      estudiante.nombres,
      estudiante.apellidos,
      estudiante.correoPersonal,
      estudiante.correoInstitucional,
      estudiante.telefono,
    ].join(" "), { ignoreAccents: true });
    return searchableText.includes(term);
  });
};

const reset = (context) => {
  context.dom.searchInput.value = "";
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleSearchInput = async (context, estudiantesProvider) => {
  try {
    const estudiantes = estudiantesProvider();
    const filtered = filter(context, estudiantes, context.dom.searchInput.value);
    const result = await context.options.onFilter(filtered);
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

const initEvent = (context, estudiantesProvider) => {
  initSearchInputEvent(context, estudiantesProvider);
  return true;
};

const initSearchInputEvent = (context, estudiantesProvider) => {
  context.dom.searchInput.addEventListener("input", handleSearchInput.bind(null, context, estudiantesProvider));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, onFilter, estudiantesProvider) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError, createOptions(onFilter));
  initEvent(context, estudiantesProvider);
  return context;
};

export default { init, reset, filter, validateDom };
