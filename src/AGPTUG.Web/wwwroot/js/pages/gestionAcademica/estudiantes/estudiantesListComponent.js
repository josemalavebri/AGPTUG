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
  return Boolean(dom && dom.tableBody && dom.rowTemplate && dom.countElement && dom.emptyState) &&
    Boolean(dom.rowTemplate?.content?.firstElementChild);
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, estudiantes = []) => {
  context.dom.tableBody.replaceChildren();
  setCount(context, estudiantes.length);
  if (estudiantes.length === 0) {
    context.dom.emptyState.classList.remove("d-none");
    context.dom.emptyState.textContent = "No se encontraron estudiantes.";
    return;
  }
  context.dom.emptyState.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  estudiantes.forEach((estudiante) => {
    const row = context.dom.rowTemplate.content.cloneNode(true);
    const element = row.querySelector("tr");
    element.dataset.id = estudiante.id;
    element.querySelector("[data-field=\"nombre\"]").textContent = `${estudiante.nombres} ${estudiante.apellidos}`;
    element.querySelector("[data-field=\"cedula\"]").textContent = estudiante.cedula ?? "";
    element.querySelector("[data-field=\"correoPersonal\"]").textContent = estudiante.correoPersonal ?? "—";
    element.querySelector("[data-field=\"correoInstitucional\"]").textContent = estudiante.correoInstitucional ?? "—";
    element.querySelector("[data-field=\"telefono\"]").textContent = estudiante.telefono ?? "";
    fragment.appendChild(row);
  });
  context.dom.tableBody.appendChild(fragment);
};

const setCount = (context, count) => {
  context.dom.countElement.textContent = count;
  return true;
};

const renderLoading = (context) => {
  context.dom.tableBody.innerHTML = `
<tr>
<td colspan="6" class="text-center text-muted py-4">
Cargando estudiantes...
</td>
</tr>
`;
  context.dom.emptyState.classList.add("d-none");
  setCount(context, 0);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleTableBodyClick = async (context, onEdit, onDelete, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button)
      return false;
    const row = button.closest("tr");
    const id = Number(row?.dataset.id);
    if (!id)
      return false;
    const action = button.dataset.action;
    if (action === "edit")
      await onEdit(id);
    if (action === "delete")
      await onDelete(id);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context, onEdit, onDelete) => {
  initTableBodyClickEvent(context, onEdit, onDelete);
  return true;
};

const initTableBodyClickEvent = (context, onEdit, onDelete) => {
  context.dom.tableBody.addEventListener("click", handleTableBodyClick.bind(null, context, onEdit, onDelete));
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeComponent = (context) => {
  if (!context.dom.tableBody || !context.dom.rowTemplate || !context.dom.countElement || !context.dom.emptyState) {
    throw new Error("No se encontraron todos los elementos necesarios para el listado de estudiantes.");
  }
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
  if (!initializeComponent(context))
    return null;
  return context;
};

export default { init, render, setCount, initEvent, renderLoading, validateDom };
