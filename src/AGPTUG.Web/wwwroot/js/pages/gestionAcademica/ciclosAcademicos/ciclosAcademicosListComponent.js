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
  return Boolean(dom && dom.cicloContainer && dom.cicloTemplate) &&
    Boolean(dom.cicloTemplate?.content?.firstElementChild);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, value) => {
  if (!value)
    return "—";
  const [year, month, day] = value.split("-");
  if (!year || !month || !day)
    return value;
  return `${day}/${month}/${year}`;
};

const getEstadoClass = (context, estado) => {
  const normalized = estado?.trim().toLowerCase();
  const classes = {
    vigente: "text-bg-success",
    cerrado: "text-bg-secondary",
    planificado: "text-bg-info"
  };
  return classes[normalized] ?? "text-bg-light";
};

const setContent = (context, container, selector, value) => {
  const element = container.querySelector(selector);
  if (element) {
    element.textContent = value ?? "";
  }
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderEmptyState = (context) => {
  if (!context.dom.emptyStateContainer)
    return;
  context.dom.emptyStateContainer.replaceChildren(context.dependencies.emptyStateUI.createEmptyState({
    icon: "bi-calendar-range",
    title: "No se encontraron ciclos",
    description: "No hay ciclos académicos que coincidan con la búsqueda."
  }));
  context.dom.emptyStateContainer.classList.remove("d-none");
};

const renderCiclos = (context, ciclos = []) => {
  if (!context.dom.cicloContainer || !Array.isArray(ciclos))
    return;
  context.dom.cicloContainer.replaceChildren();
  if (ciclos.length === 0) {
    renderEmptyState(context);
    return;
  }
  context.dom.emptyStateContainer?.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  ciclos.forEach((ciclo) => {
    const element = createCicloElement(context, ciclo);
    if (element) {
      fragment.appendChild(element);
    }
  });
  context.dom.cicloContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createCicloElement = (context, ciclo) => {
  if (!context.dom.cicloTemplate)
    return null;
  const clone = context.dom.cicloTemplate.content.cloneNode(true);
  const cicloElement = clone.querySelector(".ciclo-item");
  if (cicloElement) {
    cicloElement.dataset.cicloId = ciclo.id;
  }
  setContent(context, clone, ".ciclo-name", ciclo.nombre);
  setContent(context, clone, ".ciclo-id", `ID: ${ciclo.id}`);
  setContent(context, clone, ".ciclo-fecha-inicio", formatDate(context, ciclo.fechaInicio));
  setContent(context, clone, ".ciclo-fecha-fin", formatDate(context, ciclo.fechaFin));
  const estadoElement = clone.querySelector(".ciclo-estado");
  if (estadoElement) {
    estadoElement.textContent = ciclo.estadoCiclo ?? "Sin estado";
    estadoElement.classList.add(getEstadoClass(context, ciclo.estadoCiclo));
  }
  return clone;
};

const handleCicloContainerClick = async (context, onEdit, onDelete, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button || !context.dom.cicloContainer.contains(button))
      return false;
    const cicloElement = button.closest(".ciclo-item");
    const cicloId = Number(cicloElement?.dataset.cicloId);
    if (!cicloId)
      return false;
    switch (button.dataset.action) {
      case "edit":
        await onEdit?.(cicloId);
        break;
      case "delete":
        await onDelete?.(cicloId);
        break;
    }
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context, { onEdit, onDelete }) => {
  initCicloContainerClickEvent(context, onEdit, onDelete);
  return true;
};

const initCicloContainerClickEvent = (context, onEdit, onDelete) => {
  context.dom.cicloContainer?.addEventListener("click", handleCicloContainerClick.bind(null, context, onEdit, onDelete));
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

export default { init, renderCiclos, initEvent, validateDom };
