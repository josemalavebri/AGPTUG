// ======================================================
// IMPORTACIONES
// ======================================================

import { getAreaAction, initAreaRowDom } from "./areasConocimientoDom.js";
import errors from "../../../infrastructure/errors.js";

// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  const row = dom.rowTemplate?.content.firstElementChild;
  return Boolean(
    dom.tableBody && dom.emptyState &&
    row?.matches("tr.area-row") &&
    row.querySelector('[data-field="nombre"]') &&
    row.querySelector('[data-field="descripcion"]') &&
    row.querySelector('[data-field="id"]'),
  );
};

// ======================================================
// RENDERIZADO
// ======================================================

const createAreaRow = (context, area) => {
  const rowDom = initAreaRowDom(context.dom.rowTemplate);
  rowDom.row.dataset.areaId = String(area.id);
  rowDom.nombreElement.textContent = area.nombre;
  rowDom.descripcionElement.textContent = area.descripcion ?? "";
  rowDom.idElement.textContent = String(area.id);
  return rowDom.row;
};

const renderEmptyState = (context) => {
  context.dom.emptyState.replaceChildren(context.emptyStateUI.createEmptyState({
    icon: "bi-lightbulb",
    title: "No se encontraron áreas",
    description: "No hay áreas de conocimiento que coincidan con la búsqueda.",
  }));
};

const renderAreas = (context, areas) => {
  context.dom.tableBody.replaceChildren(...areas.map(createAreaRow.bind(null, context)));
  context.dom.emptyState.classList.toggle("d-none", areas.length > 0);
  if (areas.length === 0) renderEmptyState(context);
};

// ======================================================
// EVENTOS
// ======================================================

const handleAreaAction = async (context, event) => {
  try {
    const selected = getAreaAction(context.dom.tableBody, event);
    if (!selected) return { success: false, reason: "invalid" };
    if (selected.action === "edit") return await context.actions.onEdit(selected.id);
    if (selected.action === "delete") return await context.actions.onDelete(selected.id);
    return { success: false, reason: "invalid" };
  } catch (error) {
    const result = context.onError(errors.createClientError(error));
    return result;
  }
};

const initEvent = (context) => {
  context.dom.tableBody.addEventListener("click", handleAreaAction.bind(null, context));
  return true;
};

// ======================================================
// INICIALIZACIÓN DEL COMPONENTE
// ======================================================

const createContext = (dom, emptyStateUI, actions, onError) => {
  return { dom, emptyStateUI, actions, onError };
};

const init = (dom, dependencies, onError, actions) => {
  if (!validateDom(dom)) return null;
  if (typeof onError !== "function") return null;

  const context = createContext(dom, dependencies.emptyState, actions, onError);
  if (!initEvent(context)) return null;

  return context;
};

export default { init, renderAreas };
