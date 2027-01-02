// ======================================================
// IMPORTACIONES
// ======================================================

import sublineasList from "./sublineasInvestigacionListComponent.js";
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
  return Boolean(dom && dom.tableBody && dom.rowTemplate && dom.emptyState) &&
    sublineasList.validateDom(dom.components.sublineasList) &&
    Boolean(dom.rowTemplate?.content?.firstElementChild);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderEmptyState = (context) => {
  context.dom.emptyState.replaceChildren(context.dependencies.emptyStateUI.createEmptyState({
    icon: "bi-diagram-3",
    title: "No se encontraron líneas",
    description: "No hay líneas de investigación que coincidan con la búsqueda."
  }));
  context.dom.emptyState.classList.remove("d-none");
};

const renderSublineas = (context, linea, sublineas) => {
  const host = context.dom.tableBody.querySelector(`.sublineas-host[data-linea-id="${Number(linea.id)}"]`);
  if (host)
    sublineasList.renderSublineas(context.components.sublineasList, host, linea, sublineas);
  const count = context.dom.tableBody.querySelector(`.linea-row[data-linea-id="${Number(linea.id)}"]`)?.querySelector("[data-field=\"totalSublineas\"]");
  if (count)
    count.textContent = sublineas.length;
};

const renderLineas = (context, lineas = [], sublineasCache = new Map()) => {
  if (!context.dom.tableBody || !context.dom.rowTemplate)
    return;
  context.dom.tableBody.replaceChildren();
  if (lineas.length === 0) {
    renderEmptyState(context);
    return;
  }
  context.dom.emptyState.classList.add("d-none");
  lineas.forEach((linea) => {
    const fragment = context.dom.rowTemplate.content.cloneNode(true);
    const lineaRow = fragment.querySelector(".linea-row");
    const sublineasRow = fragment.querySelector(".sublineas-row");
    const host = sublineasRow.querySelector(".sublineas-host");
    lineaRow.dataset.lineaId = linea.id;
    sublineasRow.dataset.lineaId = linea.id;
    lineaRow.querySelector("[data-field=\"nombre\"]").textContent = linea.nombre;
    lineaRow.querySelector("[data-field=\"descripcion\"]").textContent = linea.descripcion || "—";
    lineaRow.querySelector("[data-field=\"id\"]").textContent = String(linea.id);
    host.dataset.lineaId = linea.id;
    const cachedSublineas = sublineasCache.get(Number(linea.id));
    const totalSublineas = lineaRow.querySelector("[data-field=\"totalSublineas\"]");
    totalSublineas.textContent = cachedSublineas?.length ?? linea.totalSublineas;
    if (cachedSublineas) {
      sublineasList.renderSublineas(context.components.sublineasList, host, linea, cachedSublineas);
    }
    context.dom.tableBody.append(fragment);
  });
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleTableBodyClick = async (context, onToggleSublineas, onEdit, onDelete, onEditSublinea, onDeleteSublinea, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button || !context.dom.tableBody.contains(button))
      return false;
    const lineaRow = button.closest(".linea-row");
    const sublineasRow = button.closest(".sublineas-row");
    const lineaId = Number(lineaRow?.dataset.lineaId ?? sublineasRow?.dataset.lineaId);
    if (!lineaId)
      return false;
    switch (button.dataset.action) {
      case "toggle-sublineas": {
        const detailsRow = lineaRow.nextElementSibling;
        const isExpanded = !detailsRow.classList.contains("d-none");
        detailsRow.classList.toggle("d-none", isExpanded);
        button.setAttribute("aria-expanded", String(!isExpanded));
        if (!isExpanded)
          await onToggleSublineas?.(lineaId);
        break;
      }
      case "edit":
        await onEdit?.(lineaId);
        break;
      case "delete":
        await onDelete?.(lineaId);
        break;
      case "edit-sublinea": {
        const sublineaId = Number(button.closest(".sublinea-row")?.dataset.sublineaId);
        if (sublineaId)
          await onEditSublinea?.(sublineaId);
        break;
      }
      case "delete-sublinea": {
        const sublineaId = Number(button.closest(".sublinea-row")?.dataset.sublineaId);
        if (sublineaId)
          await onDeleteSublinea?.(sublineaId);
        break;
      }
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

const initEvent = (context, { onToggleSublineas, onEdit, onDelete, onEditSublinea, onDeleteSublinea, }) => {
  initTableBodyClickEvent(context, onToggleSublineas, onEdit, onDelete, onEditSublinea, onDeleteSublinea);
  return true;
};

const initTableBodyClickEvent = (context, onToggleSublineas, onEdit, onDelete, onEditSublinea, onDeleteSublinea) => {
  context.dom.tableBody?.addEventListener("click", handleTableBodyClick.bind(null, context, onToggleSublineas, onEdit, onDelete, onEditSublinea, onDeleteSublinea));
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.sublineasList = sublineasList.init(context.dom.components.sublineasList, context.dependencies, context.onError);
  if (!context.components.sublineasList)
    return false;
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
  if (!initComponents(context)) {
    return null;
  }
  initEvent(context, actions);
  return context;
};

export default { init, renderLineas, renderSublineas, validateDom };
