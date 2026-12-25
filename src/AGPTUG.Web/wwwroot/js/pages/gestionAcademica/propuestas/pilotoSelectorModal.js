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
  context.state.debounceTimer = null;
  context.state.requestId = 0;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.modalElement && dom.searchInput && dom.clearButton && dom.initialState && dom.loadingState && dom.resultsContainer && dom.emptyState && dom.errorState && dom.pilotoAnterior);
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
    const response = await context.dependencies.pilotoService.getAll({
      buscar: term
    });
    if (currentRequestId !== context.state.requestId)
      return false;
    const pilotos = Array.isArray(response) ? response : (response?.data ?? []);
    const availablePilotos = pilotos.filter((piloto) => piloto.activo === true && piloto.estadoVigencia !== "Vencido");
    if (availablePilotos.length === 0) {
      showState(context, "empty");
      return false;
    }
    availablePilotos.forEach((piloto) => {
      context.dom.resultsContainer.appendChild(createResult(context, piloto));
    });
    showState(context, "results");
  }
  catch (error) {
    if (currentRequestId !== context.state.requestId)
      return { success: false, reason: "superseded" };
    showState(context, "error");
    return context.onError(error);
  }
  return true;
};

const showState = (context, state) => {
  context.dom.initialState.classList.toggle("d-none", state !== "initial");
  context.dom.loadingState.classList.toggle("d-none", state !== "loading");
  context.dom.resultsContainer.classList.toggle("d-none", state !== "results");
  context.dom.emptyState.classList.toggle("d-none", state !== "empty");
  context.dom.errorState.classList.toggle("d-none", state !== "error");
  return true;
};

const clearResults = (context) => {
  context.dom.resultsContainer.replaceChildren();
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const open = (context) => {
  reset(context);
  context.state.modal.show();
  return true;
};

const createResult = (context, piloto) => {
  const button = context.dependencies.root.createElement("button");
  button.type = "button";
  button.className = "list-group-item list-group-item-action";
  const title = context.dependencies.root.createElement("div");
  title.className = "fw-semibold";
  title.textContent = piloto.titulo;
  const details = context.dependencies.root.createElement("small");
  details.className = "text-muted";
  details.textContent = `${piloto.cicloInicio} · ${piloto.estadoVigencia}`;
  button.append(title, details);
  initSelectPilotoEvent(context, button, piloto);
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
  context.state.debounceTimer = setTimeout(handlePilotoSearchTimeout.bind(null, context, term), 350);
  return true;
};

const handleClear = (context) => {
  reset(context);
  context.dom.searchInput.focus();
  return true;
};

const handleSelectPiloto = async (context, piloto) => {
  try {
    await context.options.onSelect?.(piloto);
    context.state.modal.hide();
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handlePilotoSearchTimeout = async (context, term) => {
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

const handleModalElementShownBsModal = async (context) => {
  try {
    context.dom.searchInput.focus();
    return true;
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

const handleBuscarPilotoClick = async (context, ...args) => {
  try {
    return await open(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initSelectPilotoEvent = (context, button, piloto) => {
  button.addEventListener("click", handleSelectPiloto.bind(null, context, piloto));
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

const initModalElementShownBsModalEvent = (context) => {
  context.dom.modalElement.addEventListener("shown.bs.modal", handleModalElementShownBsModal.bind(null, context));
  return true;
};

const initModalElementHiddenBsModalEvent = (context) => {
  context.dom.modalElement.addEventListener("hidden.bs.modal", handleModalElementHiddenBsModal.bind(null, context));
  return true;
};

const initBuscarPilotoButtonClickEvent = (context) => {
  context.dom.buscarPilotoButtonElement?.addEventListener("click", handleBuscarPilotoClick.bind(null, context));
  return true;
};

const initEvents = (context) => {
  if (!context.dom.modalElement) {
    return null;
  }
  initSearchInputEvent(context);
  initClearButtonClickEvent(context);
  initModalElementShownBsModalEvent(context);
  initModalElementHiddenBsModalEvent(context);
  initBuscarPilotoButtonClickEvent(context);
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
  if (!initEvents(context))
    return null;
  return context;
};

export default { init, open, reset, validateDom };
