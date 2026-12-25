// ======================================================
// IMPORTACIONES
// ======================================================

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

const formatDate = (context, value) => {
  if (!value)
    return "—";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return value;
  }
  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    timeZone: "UTC"
  }).format(date);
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
  const dateCell = createCell(context, formatDate(context, propuesta.fechaRegistro));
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
  const search = context.dom.searchInput?.value.trim().toLowerCase() || "";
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
  context.dom.tableBody.replaceChildren();
  filteredPropuestas.forEach((propuesta) => {
    context.dom.tableBody.append(renderRow(context, propuesta));
  });
  context.dom.emptyState?.classList.toggle("d-none", filteredPropuestas.length > 0);
  if (context.dom.proposalCount) {
    context.dom.proposalCount.textContent = filteredPropuestas.length;
  }
  if (context.dom.countElement) {
    context.dom.countElement.textContent = `Mostrando ${filteredPropuestas.length} de ${context.state.propuestas.length} propuestas`;
  }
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
  const normalized = estado.toLowerCase();
  badge.className = "badge";
  if (normalized.includes("aprob")) {
    badge.classList.add("bg-success-subtle", "text-success");
  }
  else if (normalized.includes("rechaz")) {
    badge.classList.add("bg-danger-subtle", "text-danger");
  }
  else if (normalized.includes("observ") ||
    normalized.includes("pendient") ||
    normalized.includes("cambio")) {
    badge.classList.add("bg-warning-subtle", "text-warning-emphasis");
  }
  else {
    badge.classList.add("bg-secondary-subtle", "text-secondary");
  }
  badge.textContent = estado;
  return badge;
};

const createActionButton = (context, propuesta, asignacion) => {
  const button = context.dependencies.root.createElement("button");
  button.type = "button";
  button.className = "btn btn-sm";
  const estadoId = Number(asignacion?.estadoAsignacionId);
  if (!asignacion || estadoId === 1) {
    button.classList.add("btn-primary");
    button.innerHTML = "<i class=\"bi bi-person-plus me-1\"></i> Asignar";
    initButtonClickEvent(context, button, propuesta);
    return button;
  }
  if (estadoId === 3) {
    button.classList.add("btn-outline-warning");
    button.innerHTML = "<i class=\"bi bi-arrow-repeat me-1\"></i> Cambiar revisor";
    initAssignReviewerEvent(context, button, propuesta);
    return button;
  }
  if (estadoId === 2) {
    button.classList.add("btn-outline-success");
    button.disabled = true;
    button.innerHTML = '<i class="bi bi-check-circle me-1"></i> Asignado';
    return button;
  }
  button.classList.add("btn-outline-secondary");
  button.disabled = true;
  button.textContent = "No disponible";
  return button;
};

const handleAssignReviewer = async (context, propuesta) => {
  try {
    return await context.options.onAssign(propuesta);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleSearchInput = async (context, ...args) => {
  try {
    return await render(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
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
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError, createOptions(options));
  initializeState(context);
  if (!initEvent(context))
    return null;
  return context;
};

export default { init, setData, render, validateDom };
