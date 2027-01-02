// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import { getReviewProgressClass } from "../../../constants/reviewStatus.js";
import { normalizeSearchText } from "../../../utils/presentation/text.js";
import { formatLocalizedDate } from "../../../utils/presentation/date.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError, options = {}) => {
  return { dom, dependencies, onError, options, state: {}, components: {} };
};

const createOptions = ({ onAssign }) => {
  return { onAssign };
};

const initializeState = (context) => {
  context.state.propuestas = [];
  context.state.asignaciones = [];
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.tableBody);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (value) => {
  return formatLocalizedDate(value, {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    timeZone: "UTC"
  }, "—", value);
};

const getAsignacion = (context, propuestaId) => {
  return context.state.asignaciones.find((asignacion) => Number(asignacion.propuestaId) === Number(propuestaId));
};

const getEstudiantes = (context, propuesta) => {
  return (propuesta.participantes ?? [])
    .map((estudiante) => `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim())
    .filter(Boolean);
};

const setData = (context, nuevasPropuestas = [], nuevasAsignaciones = []) => {
  context.state.propuestas = Array.isArray(nuevasPropuestas) ? nuevasPropuestas : [];
  context.state.asignaciones = Array.isArray(nuevasAsignaciones) ? nuevasAsignaciones : [];
  render(context);
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderRow = (context, propuesta) => {
  const asignacion = getAsignacion(context, propuesta.id);
  const row = context.dependencies.root.createElement("tr");
  const titleCell = createCell(context, propuesta.titulo || "Sin título", "ps-4 fw-semibold");
  const estudiantes = getEstudiantes(context, propuesta);
  const studentsCell = createCell(context, estudiantes.join(" / ") || "Sin estudiantes");
  const dateCell = createCell(context, formatDate(propuesta.fechaRegistro));
  const reviewerCell = createCell(context, asignacion?.revisor || "Sin asignar", asignacion ? "fw-medium" : "text-muted");
  const assignmentCell = context.dependencies.root.createElement("td");
  assignmentCell.append(createAssignmentBadge(context, asignacion));
  const revisionCell = context.dependencies.root.createElement("td");
  revisionCell.append(createRevisionBadge(context, asignacion));
  const actionCell = context.dependencies.root.createElement("td");
  actionCell.className = "text-center pe-4";
  actionCell.append(createActionButton(context, propuesta, asignacion));
  row.append(titleCell, studentsCell, dateCell, reviewerCell, assignmentCell, revisionCell, actionCell);
  return row;
};

const render = (context) => {
  const search = normalizeSearchText(context.dom.searchInput?.value);
  const filteredPropuestas = context.state.propuestas.filter((propuesta) => {
    const asignacion = getAsignacion(context, propuesta.id);
    const estudiantes = getEstudiantes(context, propuesta).join(" ");
    const contenido = [
      propuesta.titulo,
      estudiantes,
      asignacion?.revisor,
      asignacion?.estadoAsignacion,
      asignacion?.estadoRevision,
    ].filter(Boolean).join(" ").toLowerCase();
    return contenido.includes(search);
  });
  pagination.render(context, filteredPropuestas, items => {
    context.dom.tableBody.replaceChildren(...items.map(renderRow.bind(null, context)));
  });
  context.dom.emptyState?.classList.toggle("d-none", filteredPropuestas.length > 0);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createCell = (context, content, className = "") => {
  const cell = context.dependencies.root.createElement("td");
  cell.textContent = content ?? "";
  if (className) {
    cell.className = className;
  }
  return cell;
};

const createAssignmentBadge = (context, asignacion) => {
  const badge = context.dependencies.root.createElement("span");
  if (!asignacion) {
    badge.className = "badge bg-secondary-subtle text-secondary";
    badge.textContent = "Sin asignar";
    return badge;
  }
  badge.className = "badge";
  switch (Number(asignacion.estadoAsignacionId)) {
    case 1:
      badge.classList.add("bg-secondary-subtle", "text-secondary");
      badge.textContent = "Pendiente";
      break;
    case 2:
      badge.classList.add("bg-success-subtle", "text-success");
      badge.textContent = "Asignado";
      break;
    case 3:
      badge.classList.add("bg-warning-subtle", "text-warning-emphasis");
      badge.textContent = "Cambio sugerido";
      break;
    default:
      badge.classList.add("bg-secondary-subtle", "text-secondary");
      badge.textContent = asignacion.estadoAsignacion || "Desconocido";
  }
  return badge;
};

const createRevisionBadge = (context, asignacion) => {
  if (!asignacion) {
    const text = context.dependencies.root.createElement("span");
    text.className = "text-muted";
    text.textContent = "—";
    return text;
  }
  const badge = context.dependencies.root.createElement("span");
  const estado = asignacion.estadoRevision || "Sin estado";
  badge.className = "badge " + getReviewProgressClass(estado, { assignmentList: true });
  badge.textContent = estado;
  return badge;
};

const createActionButton = (context, propuesta, asignacion) => {
  const button = context.dependencies.root.createElement("button");
  button.type = "button";
  button.className = "btn btn-sm btn-ghost btn-ghost--row";
  const estadoId = Number(asignacion?.estadoAsignacionId);
  let label = "No disponible";
  let icon = "bi-dash-lg";
  if (!asignacion || estadoId === 1) {
    label = "Asignar revisor";
    icon = "bi-person-plus";
    initButtonClickEvent(context, button, propuesta);
  }
  else if (estadoId === 3) {
    label = "Cambiar revisor";
    icon = "bi-arrow-repeat";
    initAssignReviewerEvent(context, button, propuesta);
  }
  else if (estadoId === 2) {
    label = "Revisor asignado";
    icon = "bi-check-circle";
    button.disabled = true;
  }
  else {
    button.disabled = true;
  }
  button.title = label;
  button.setAttribute("aria-label", label);
  button.innerHTML = `<i class="bi ${icon}" aria-hidden="true"></i>`;
  return button;
};

const handleAssignReviewer = async (context, propuesta) => {
  try {
    const result = await context.options.onAssign(propuesta);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleSearchInput = async (context, ...args) => {
  try {
    const result = await render(context, ...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initAssignReviewerEvent = (context, button, propuesta) => {
  button.addEventListener("click", handleAssignReviewer.bind(null, context, propuesta));
  return true;
};

const initButtonClickEvent = (context, button, propuesta) => {
  button.addEventListener("click", handleAssignReviewer.bind(null, context, propuesta));
  return true;
};

const initSearchInputEvent = (context) => {
  context.dom.searchInput?.addEventListener("input", handleSearchInput.bind(null, context));
  return true;
};

const initEvent = (context) => {
  initSearchInputEvent(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, options = {}) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError, createOptions(options));
  initializeState(context);
  if (!initEvent(context)) {
    return null;
  }
  return context;
};

export default { init, setData, render, validateDom };
