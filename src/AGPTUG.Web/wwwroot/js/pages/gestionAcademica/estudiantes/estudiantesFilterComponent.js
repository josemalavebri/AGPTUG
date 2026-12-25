// ======================================================
// IMPORTACIONES
// ======================================================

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

const normalize = (context, value) => {
  return String(value ?? "")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .toLowerCase()
    .trim();
};

const filter = (context, estudiantes, search) => {
  const term = normalize(context, search);
  if (!term)
    return estudiantes;
  return estudiantes.filter((estudiante) => {
    const searchableText = normalize(context, [
      estudiante.cedula,
      estudiante.nombres,
      estudiante.apellidos,
      estudiante.correo,
      estudiante.telefono,
    ].join(" "));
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
    return await context.options.onFilter(filtered);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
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

const init = (dom, dependencies, onError, onFilter) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError, createOptions(onFilter));
  return context;
};

export default { init, initEvent, reset, filter, validateDom };
