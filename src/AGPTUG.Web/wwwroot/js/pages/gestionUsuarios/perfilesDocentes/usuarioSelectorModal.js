// IMPORTACIONES
import selector from "../../../components/ui/forms/searchSelectorModal.js";

// RENDERIZADO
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
  return button;
};

// CONSULTA Y SELECCIÓN
const loadItems = (context, term) => {
  const personas = context.options.getPersonas();
  if (!Array.isArray(personas)) throw new Error("El catálogo de usuarios no es válido.");
  const normalizedTerm = term.toLocaleLowerCase("es");
  return personas.filter((persona) =>
    [(persona.nombres ?? "") + " " + (persona.apellidos ?? ""), persona.cedula, persona.correo]
      .some((value) => String(value ?? "").toLocaleLowerCase("es").includes(normalizedTerm)));
};
const onSelect = (context, persona) => {
  context.dom.personaSelect.value = String(persona.id);
  context.dom.personaSelect.dispatchEvent(new Event("change", { bubbles: true }));
};

// VALIDACIÓN DEL DOM
const validateDom = (dom) => Boolean(dom?.openButton && dom.personaSelect && selector.validateDom(dom));

// ACCIONES
const open = (context) => selector.open(context.components.selector);
const reset = (context) => selector.reset(context.components.selector);

// REGISTRO DE EVENTOS
const initEvent = (context) => {
  context.dom.openButton.addEventListener("click", open.bind(null, context));
};

// INICIALIZACIÓN
const init = (dom, dependencies, onError, options = {}) => {
  if (!validateDom(dom) || typeof options.getPersonas !== "function") return null;
  const context = { dom, dependencies, onError, options, state: {}, components: {} };
  context.components.selector = selector.init(dom, dependencies, onError, {
    loadItems: loadItems.bind(null, context),
    createResult: createResult.bind(null, context),
    onSelect: onSelect.bind(null, context)
  });
  if (!context.components.selector) return null;
  initEvent(context);
  return context;
};

export default { init, open, reset, validateDom };
