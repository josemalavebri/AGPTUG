// ======================================================
// IMPORTACIONES
// ======================================================

import { formatCalendarDate } from "../../../utils/presentation/date.js";
import { setTextIn } from "../../../utils/interaction/dom.js";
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

const getEstadoClass = (context, estado) => {
  const normalized = estado?.trim().toLowerCase();
  const classes = {
    vigente: "text-bg-success",
    cerrado: "text-bg-secondary",
    planificado: "text-bg-info"
  };
  return classes[normalized] ?? "text-bg-light";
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
  if (!context.dom.cicloTemplate) {
    return null;
  }
  const clone = context.dom.cicloTemplate.content.cloneNode(true);
  const cicloElement = clone.querySelector(".ciclo-item");
  if (cicloElement) {
    cicloElement.dataset.cicloId = ciclo.id;
  }
  setTextIn(clone, ".ciclo-name", ciclo.nombre);
  setTextIn(clone, ".ciclo-id", String(ciclo.id));
  setTextIn(clone, ".ciclo-fecha-inicio", formatCalendarDate(ciclo.fechaInicio, "—"));
  setTextIn(clone, ".ciclo-fecha-fin", formatCalendarDate(ciclo.fechaFin, "—"));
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
    const result = context.onError(errors.normalizeClientError(error));
    return result;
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

const init = (dom, dependencies, onError, actions) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initEvent(context, actions);
  return context;
};

export default { init, renderCiclos, validateDom };
