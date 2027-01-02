// IMPORTACIONES
import selector from "../../../components/ui/forms/searchSelectorModal.js";

// RENDERIZADO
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
  const other = context.state.targetSelect?.id === "estudiante1" ? context.dom.estudiante2Element : context.dom.estudiante1Element;
  if (Number(other?.dataset.selectionId) === Number(estudiante.id)) {
    button.disabled = true;
    button.title = "Este estudiante ya está seleccionado.";
  }
  return button;
};

// CONSULTA Y SELECCIÓN
const loadItems = (context, term) => context.dependencies.estudianteService.getParaSelector(term);
const onSelect = (context, estudiante) => context.options.onSelect?.({ select: context.state.targetSelect, estudiante });
const handleOpen = (context, button) => {
  const select = context.dom.bySelector["#" + button.dataset.estudianteTarget];
  if (!select) return false;
  return open(context, select);
};

// VALIDACIÓN DEL DOM
const validateDom = (dom) => Boolean(selector.validateDom(dom) &&
  dom.estudiante1Element && dom.estudiante2Element &&
  dom.bySelector?.["#estudiante1"] === dom.estudiante1Element &&
  dom.bySelector?.["#estudiante2"] === dom.estudiante2Element &&
  dom.dataEstudianteTargetElement?.length &&
  Array.from(dom.dataEstudianteTargetElement).every((button) =>
    dom.bySelector["#" + button.dataset.estudianteTarget]));

// ACCIONES
const open = (context, select) => {
  context.state.targetSelect = select;
  return selector.open(context.components.selector);
};
const reset = (context) => selector.reset(context.components.selector);

// REGISTRO DE EVENTOS
const initOpenEvent = (context, button) => {
  button.addEventListener("click", handleOpen.bind(null, context, button));
};

const initEvents = (context) => {
  context.dom.dataEstudianteTargetElement.forEach(initOpenEvent.bind(null, context));
};

// INICIALIZACIÓN
const init = (dom, dependencies, onError, options = {}) => {
  if (!validateDom(dom)) return null;
  const context = { dom, dependencies, onError, options, state: {}, components: {} };
  context.components.selector = selector.init(dom, dependencies, onError, {
    loadItems: loadItems.bind(null, context),
    createResult: createResult.bind(null, context),
    onSelect: onSelect.bind(null, context)
  });
  if (!context.components.selector) return null;
  initEvents(context);
  return context;
};

export default { init, open, reset, validateDom };
