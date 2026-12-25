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

const createOptions = ({ onSelect }) => {
  return { onSelect };
};

const initializeState = (context) => {
  context.state.modal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.modalElement);
  context.state.targetSelect = null;
  context.state.debounceTimer = null;
  context.state.requestId = 0;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.modalElement && dom.searchInput && dom.clearButton && dom.loading && dom.initial && dom.results && dom.empty && dom.error);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const reset = (context) => {
  clearTimeout(context.state.debounceTimer);
  context.state.requestId++;
  context.dom.searchInput.value = "";
  clearResults(context);
  showState(context, "initial");
  return true;
};

const search = async (context, term) => {
  const currentRequestId = ++context.state.requestId;
  showState(context, "loading");
  clearResults(context);
  try {
    const response = await context.dependencies.estudianteService.getAll({
      buscar: term,
      activo: true
    });
    if (currentRequestId !== context.state.requestId)
      return false;
    const estudiantes = Array.isArray(response) ? response : (response?.data ?? []);
    if (estudiantes.length === 0) {
      showState(context, "empty");
      return false;
    }
    estudiantes.forEach((estudiante) => {
      const button = createResult(context, estudiante);
      const otherSelect = context.state.targetSelect?.id === "estudiante1" ? context.dom.estudiante2Element : context.dom.estudiante1Element;
      if (otherSelect?.value && Number(otherSelect.value) === estudiante.id) {
        button.disabled = true;
        button.title = "Este estudiante ya está seleccionado.";
      }
      context.dom.results.appendChild(button);
    });
    showState(context, "results");
  }
  catch (exception) {
    if (currentRequestId !== context.state.requestId)
      return { success: false, reason: "superseded" };
    showState(context, "error");
    return context.onError(exception);
  }
  return true;
};

const showState = (context, state) => {
  context.dom.loading.classList.toggle("d-none", state !== "loading");
  context.dom.initial.classList.toggle("d-none", state !== "initial");
  context.dom.empty.classList.toggle("d-none", state !== "empty");
  context.dom.error.classList.toggle("d-none", state !== "error");
  context.dom.results.classList.toggle("d-none", state !== "results");
  return true;
};

const clearResults = (context) => {
  context.dom.results.replaceChildren();
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const open = (context, select) => {
  context.state.targetSelect = select;
  reset(context);
  context.state.modal.show();
  context.dom.searchInput.focus();
  return true;
};

const createResult = (context, estudiante) => {
  const button = context.dependencies.root.createElement("button");
  button.type = "button";
  button.className = "list-group-item list-group-item-action";
  const content = context.dependencies.root.createElement("div");
  content.className =
    "d-flex justify-content-between align-items-center gap-3";
  const information = context.dependencies.root.createElement("div");
  const name = context.dependencies.root.createElement("div");
  name.className = "fw-semibold";
  name.textContent =
    `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim();
  const details = context.dependencies.root.createElement("div");
  details.className = "small text-muted";
  details.textContent = `${estudiante.cedula ?? ""} · ${estudiante.correo ?? ""}`;
  const icon = context.dependencies.root.createElement("i");
  icon.className = "bi bi-plus-circle text-primary fs-5";
  information.append(name, details);
  content.append(information, icon);
  button.appendChild(content);
  initSelectStudentEvent(context, button, estudiante);
  return button;
};

const handleSearch = (context) => {
  clearTimeout(context.state.debounceTimer);
  const term = context.dom.searchInput.value.trim();
  context.state.requestId++;
  clearResults(context);
  if (term.length < 2) {
    showState(context, "initial");
    return false;
  }
  context.state.debounceTimer = setTimeout(handleStudentSearchTimeout.bind(null, context, term), 350);
  return true;
};

const handleClear = (context) => {
  reset(context);
  context.dom.searchInput.focus();
  return true;
};

const handleSelectStudent = async (context, estudiante) => {
  try {
    if (!context.state.targetSelect)
      return false;
    await context.options.onSelect?.({
      select: context.state.targetSelect,
      estudiante
    });
    context.state.modal.hide();
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleStudentSearchTimeout = async (context, term) => {
  try {
    return await search(context, term);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleSearchInput = async (context, ...args) => {
  try {
    return await handleSearch(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleClearClick = async (context, ...args) => {
  try {
    return await handleClear(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleModalElementHiddenBsModal = async (context, ...args) => {
  try {
    return await reset(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleOpenStudentSelector = async (context, button) => {
  try {
    const targetId = button.dataset.estudianteTarget;
    const select = context.dom.bySelector[`#${targetId}`];
    if (!select)
      return false;
    open(context, select);
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initOpenStudentSelectorEvent = (context, button) => {
  button.addEventListener("click", handleOpenStudentSelector.bind(null, context, button));
  return true;
};

const initEvents = (context) => {
  initSearchInputEvent(context);
  initClearButtonClickEvent(context);
  initModalElementHiddenBsModalEvent(context);
  context.dom.dataEstudianteTargetElement.forEach((button) => {
    initOpenStudentSelectorEvent(context, button);
  });
  return true;
};

const initSelectStudentEvent = (context, button, estudiante) => {
  button.addEventListener("click", handleSelectStudent.bind(null, context, estudiante));
  return true;
};

const initSearchInputEvent = (context) => {
  context.dom.searchInput.addEventListener("input", handleSearchInput.bind(null, context));
  return true;
};

const initClearButtonClickEvent = (context) => {
  context.dom.clearButton.addEventListener("click", handleClearClick.bind(null, context));
  return true;
};

const initModalElementHiddenBsModalEvent = (context) => {
  context.dom.modalElement.addEventListener("hidden.bs.modal", handleModalElementHiddenBsModal.bind(null, context));
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeComponent = (context) => {
  if (!context.dom.modalElement) {
    return null;
  }
  initEvents(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, options = {}) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError, createOptions(options));
  initializeState(context);
  if (!initializeComponent(context))
    return null;
  return context;
};

export default { init, open, reset, validateDom };
