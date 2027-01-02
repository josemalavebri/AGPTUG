// IMPORTACIONES
import debounce from "../../../utils/interaction/debounce.js";
import errors from "../../../infrastructure/errors.js";

// VALIDACIÓN DEL DOM
const validateDom = (dom) => Boolean(dom?.modalElement && dom.searchInput &&
  dom.clearButton && dom.loading && dom.initial && dom.results && dom.empty && dom.error);

// RENDERIZADO
const showState = (context, state) => {
  for (const name of ["loading", "initial", "results", "empty", "error"])
    context.dom[name].classList.toggle("d-none", name !== state);
};

// ACCIONES Y MANEJADORES
const reset = (context) => {
  context.state.scheduleSearch.cancel();
  context.state.requestId++;
  context.dom.searchInput.value = "";
  context.dom.results.replaceChildren();
  showState(context, "initial");
  return true;
};

const select = async (context, item) => {
  if (context.state.selecting) return false;
  context.state.selecting = true;
  try {
    const selected = await context.options.onSelect(item);
    if (selected === false) return false;
    context.state.modal.hide();
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
  finally {
    context.state.selecting = false;
  }
};

const search = async (context, term) => {
  const requestId = ++context.state.requestId;
  try {
    context.dom.results.replaceChildren();
    showState(context, "loading");
    const items = await context.options.loadItems(term);
    if (requestId !== context.state.requestId) return false;
    if (!Array.isArray(items)) throw new Error("Los resultados del selector no son válidos.");
    for (const item of items.slice(0, 5)) {
      const button = context.options.createResult(item);
      button.addEventListener("click", select.bind(null, context, item));
      context.dom.results.appendChild(button);
    }
    showState(context, items.length ? "results" : "empty");
    return true;
  }
  catch (error) {
    if (requestId !== context.state.requestId) return false;
    context.dom.results.replaceChildren();
    showState(context, "error");
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleSearch = (context) => {
  context.state.scheduleSearch.cancel();
  context.state.requestId++;
  context.dom.results.replaceChildren();
  const term = context.dom.searchInput.value.trim();
  if (term.length < 2) return search(context, "");
  showState(context, "loading");
  return context.state.scheduleSearch(term);
};

const handleClear = (context) => {
  reset(context);
  context.dom.searchInput.focus();
  return search(context, "");
};

const focusSearch = (context) => context.dom.searchInput.focus();

const handleEvent = async (context, action) => {
  try {
    const result = await action(context);
    return result;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const show = (context) => {
  reset(context);
  context.state.modal.show();
  return search(context, "");
};

const open = (context) => handleEvent(context, show);

// REGISTRO DE EVENTOS
const initSearchEvent = (context) => {
  context.dom.searchInput.addEventListener("input", handleEvent.bind(null, context, handleSearch));
};

const initClearEvent = (context) => {
  context.dom.clearButton.addEventListener("click", handleEvent.bind(null, context, handleClear));
};

const initShownEvent = (context) => {
  context.dom.modalElement.addEventListener("shown.bs.modal", handleEvent.bind(null, context, focusSearch));
};

const initHiddenEvent = (context) => {
  context.dom.modalElement.addEventListener("hidden.bs.modal", handleEvent.bind(null, context, reset));
};

const initEvents = (context) => {
  initSearchEvent(context);
  initClearEvent(context);
  initShownEvent(context);
  initHiddenEvent(context);
};

// INICIALIZACIÓN
const init = (dom, dependencies, onError, options) => {
  if (!validateDom(dom) || !dependencies.bootstrap?.Modal || typeof onError !== "function" ||
      typeof options?.loadItems !== "function" || typeof options?.createResult !== "function" ||
      typeof options?.onSelect !== "function") return null;
  const context = { dom, dependencies, onError, options, state: { requestId: 0, selecting: false } };
  context.state.modal = dependencies.bootstrap.Modal.getOrCreateInstance(dom.modalElement);
  context.state.scheduleSearch = debounce(search.bind(null, context), 350);
  initEvents(context);
  return context;
};

export default { init, open, reset, validateDom };
