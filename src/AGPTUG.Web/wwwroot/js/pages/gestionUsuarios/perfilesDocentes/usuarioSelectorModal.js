import debounce from "../../../utils/interaction/debounce.js";
import errors from "../../../infrastructure/errors.js";

const validateDom = (dom) => Boolean(dom?.modalElement && dom.openButton && dom.personaSelect &&
  dom.searchInput && dom.clearButton && dom.loading && dom.initial && dom.results && dom.empty && dom.error);

const showState = (context, state) => {
  for (const name of ["loading", "initial", "results", "empty", "error"])
    context.dom[name].classList.toggle("d-none", name !== state);
};

const reset = (context) => {
  context.state.scheduleSearch.cancel();
  context.dom.searchInput.value = "";
  context.dom.results.replaceChildren();
  showState(context, "initial");
};

const createResult = (context, persona) => {
  const document = context.dependencies.root;
  const button = document.createElement("button");
  button.type = "button";
  button.className = "list-group-item list-group-item-action";
  const content = document.createElement("div");
  content.className = "d-flex justify-content-between align-items-center gap-3";
  const information = document.createElement("div");
  const name = document.createElement("div");
  name.className = "fw-semibold";
  name.textContent = `${persona.nombres ?? ""} ${persona.apellidos ?? ""}`.trim();
  const details = document.createElement("div");
  details.className = "small text-muted";
  details.textContent = `${persona.cedula ?? ""} · ${persona.correo ?? ""}`;
  const icon = document.createElement("i");
  icon.className = "bi bi-plus-circle text-primary fs-5";
  information.append(name, details);
  content.append(information, icon);
  button.append(content);
  button.addEventListener("click", () => {
    context.dom.personaSelect.value = String(persona.id);
    context.dom.personaSelect.dispatchEvent(new Event("change", { bubbles: true }));
    context.state.modal.hide();
  });
  return button;
};

const search = (context, term) => {
  try {
    showState(context, "loading");
    const personas = context.options.getPersonas();
    if (!Array.isArray(personas)) throw new Error("El catálogo de usuarios no es válido.");
    const normalizedTerm = term.toLocaleLowerCase("es");
    const matches = personas.filter((persona) =>
      [`${persona.nombres ?? ""} ${persona.apellidos ?? ""}`, persona.cedula, persona.correo]
        .some((value) => String(value ?? "").toLocaleLowerCase("es").includes(normalizedTerm)));
    context.dom.results.replaceChildren(...matches.map((persona) => createResult(context, persona)));
    showState(context, matches.length ? "results" : "empty");
  } catch (error) {
    showState(context, "error");
    context.onError(errors.normalizeClientError(error));
  }
};

const handleSearch = (context) => {
  context.state.scheduleSearch.cancel();
  context.dom.results.replaceChildren();
  const term = context.dom.searchInput.value.trim();
  if (term.length < 2) return showState(context, "initial");
  context.state.scheduleSearch(term);
};

const initEvents = (context) => {
  context.dom.openButton.addEventListener("click", () => {
    reset(context);
    context.state.modal.show();
    context.dom.searchInput.focus();
  });
  context.dom.searchInput.addEventListener("input", () => handleSearch(context));
  context.dom.clearButton.addEventListener("click", () => {
    reset(context);
    context.dom.searchInput.focus();
  });
  context.dom.modalElement.addEventListener("hidden.bs.modal", () => reset(context));
};

const init = (dom, dependencies, onError, options) => {
  if (!validateDom(dom) || !dependencies.bootstrap?.Modal ||
      typeof onError !== "function" || typeof options?.getPersonas !== "function") return null;
  const context = { dom, dependencies, onError, options, state: {} };
  context.state.modal = dependencies.bootstrap.Modal.getOrCreateInstance(dom.modalElement);
  context.state.scheduleSearch = debounce((term) => search(context, term), 350);
  initEvents(context);
  return context;
};

export default { init, validateDom };
