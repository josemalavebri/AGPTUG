// ======================================================
// IMPORTACIONES
// ======================================================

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
  return Boolean(dom && dom.pilotoContainer && dom.pilotoTemplate) &&
    Boolean(dom.pilotoTemplate?.content?.firstElementChild);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, value) => {
  if (!value)
    return "—";
  const date = new Date(value);
  if (Number.isNaN(date.getTime()))
    return "—";
  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
};

const configureBadge = (context, element, value, classes) => {
  if (!element)
    return;
  element.classList.remove("text-bg-success", "text-bg-warning", "text-bg-danger", "text-bg-secondary");
  element.textContent = value;
  element.classList.add(classes[value] ?? "text-bg-secondary");
};
// ======================================================
// RENDERIZADO
// ======================================================

const setText = (context, container, selector, value) => {
  const element = container.querySelector(selector);
  if (element)
    element.textContent = value ?? "—";
  return true;
};

const renderEmptyState = (context) => {
  if (!context.dom.emptyStateContainer)
    return;
  context.dom.emptyStateContainer.innerHTML = `
<i class="bi bi-diagram-3 text-muted fs-1"></i>
<p class="text-muted mt-3 mb-0">
No se encontraron pilotos que coincidan con los filtros.
</p>
`;
  context.dom.emptyStateContainer.classList.remove("d-none");
};

const renderPilotos = (context, pilotos = []) => {
  if (!context.dom.pilotoContainer || !Array.isArray(pilotos))
    return;
  context.dom.pilotoContainer.replaceChildren();
  if (context.dom.pilotosCount) {
    context.dom.pilotosCount.textContent = `${pilotos.length} ${pilotos.length === 1 ? "piloto" : "pilotos"}`;
  }
  if (!pilotos.length) {
    renderEmptyState(context);
    return;
  }
  context.dom.emptyStateContainer?.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  pilotos.forEach((piloto) => {
    const element = createPilotoElement(context, piloto);
    if (element)
      fragment.appendChild(element);
  });
  context.dom.pilotoContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createPilotoElement = (context, piloto) => {
  if (!context.dom.pilotoTemplate)
    return null;
  const clone = context.dom.pilotoTemplate.content.cloneNode(true);
  const row = clone.querySelector(".piloto-item");
  row.dataset.pilotoId = piloto.id;
  setText(context, clone, ".piloto-title", piloto.titulo);
  setText(context, clone, ".piloto-version", `Versión de origen #${piloto.versionPropuestaId}`);
  setText(context, clone, ".piloto-ciclo", piloto.cicloInicio);
  setText(context, clone, ".piloto-fecha", formatDate(context, piloto.fechaCreacion));
  configureBadge(context, clone.querySelector(".piloto-vigencia"), piloto.estadoVigencia, {
    Vigente: "text-bg-success",
    "Por vencer": "text-bg-warning",
    Vencido: "text-bg-danger",
    "Sin ciclo vigente": "text-bg-secondary"
  });
  return clone;
};

const handlePilotoContainerClick = async (context, onDetail, event) => {
  try {
    const button = event.target.closest('[data-action="detail"]');
    if (!button || !context.dom.pilotoContainer.contains(button))
      return false;
    const row = button.closest(".piloto-item");
    const id = Number(row?.dataset.pilotoId);
    if (id > 0)
      await onDetail?.(id);
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context, { onDetail }) => {
  initPilotoContainerClickEvent(context, onDetail);
  return true;
};

const initPilotoContainerClickEvent = (context, onDetail) => {
  context.dom.pilotoContainer?.addEventListener("click", handlePilotoContainerClick.bind(null, context, onDetail));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, renderPilotos, initEvent, validateDom };
