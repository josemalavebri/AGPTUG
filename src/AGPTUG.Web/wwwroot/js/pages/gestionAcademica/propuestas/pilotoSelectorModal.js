// IMPORTACIONES
import selector from "../../../components/ui/forms/searchSelectorModal.js";

// RENDERIZADO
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

  return button;
};

// CONSULTA Y SELECCIÓN
const loadItems = async (context, term) => {
  const items = await context.dependencies.pilotoService.getAll({ buscar: term, orden: "Desc" });
  return items.filter((piloto) => piloto.activo === true &&
    ["Vigente", "Por vencer"].includes(piloto.estadoVigencia));
};
const onSelect = (context, piloto) => context.options.onSelect?.(piloto);

// VALIDACIÓN DEL DOM
const validateDom = (dom) => Boolean(dom?.pilotoAnterior && dom.buscarPilotoButtonElement && selector.validateDom(dom));

// ACCIONES
const open = (context) => selector.open(context.components.selector);
const reset = (context) => selector.reset(context.components.selector);

// REGISTRO DE EVENTOS
const initEvent = (context) => {
  context.dom.buscarPilotoButtonElement.addEventListener("click", open.bind(null, context));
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
  initEvent(context);
  return context;
};

export default { init, open, reset, validateDom };
