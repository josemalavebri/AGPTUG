// ======================================================
// IMPORTACIONES
// ======================================================
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.statusClasses = {
    Pendiente: "bg-secondary",
    "En proceso": "bg-primary",
    Cambio: "bg-warning text-dark",
    "Pendiente-Estudiante": "bg-info text-dark",
    Aprobado: "bg-success",
    Rechazado: "bg-danger"
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.historialContainer);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, date) => {
  if (!date)
    return "—";
  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short"
  }).format(new Date(date));
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, historial = []) => {
  if (!context.dom.historialContainer)
    return;
  context.dom.historialContainer.replaceChildren();
  if (!historial.length) {
    const row = context.dependencies.root.createElement("tr");
    const cell = context.dependencies.root.createElement("td");
    cell.colSpan = 4;
    cell.className = "text-center text-muted py-4";
    cell.textContent = "No hay revisiones registradas.";
    row.appendChild(cell);
    context.dom.historialContainer.appendChild(row);
    return;
  }
  const fragment = context.dependencies.root.createDocumentFragment();
  historial.slice().sort((a, b) => new Date(b.fechaRevision) - new Date(a.fechaRevision)).forEach((revision) => {
    fragment.appendChild(createHistoryRow(context, revision));
  });
  context.dom.historialContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createObservationList = (context, observaciones = []) => {
  const container = context.dependencies.root.createElement("div");
  if (!observaciones.length) {
    const empty = context.dependencies.root.createElement("span");
    empty.className = "text-muted small";
    empty.textContent = "Sin observaciones";
    container.appendChild(empty);
    return container;
  }
  observaciones.forEach((observacion) => {
    const item = context.dependencies.root.createElement("div");
    item.className = "mb-2";
    const content = context.dependencies.root.createElement("p");
    content.className = "mb-0 text-break";
    content.textContent = observacion.contenido;
    item.appendChild(content);
    container.appendChild(item);
  });
  return container;
};

const createHistoryRow = (context, revision) => {
  const row = context.dependencies.root.createElement("tr");
  const versionCell = context.dependencies.root.createElement("td");
  versionCell.textContent = `Versión ${revision.numeroVersion}`;
  const dateCell = context.dependencies.root.createElement("td");
  dateCell.textContent = formatDate(context, revision.fechaRevision);
  const statusCell = context.dependencies.root.createElement("td");
  const status = context.dependencies.root.createElement("span");
  status.className = `badge ${context.state.statusClasses[revision.estadoRevision] ?? "bg-secondary"}`;
  status.textContent = revision.estadoRevision;
  statusCell.appendChild(status);
  const observationsCell = context.dependencies.root.createElement("td");
  observationsCell.appendChild(createObservationList(context, revision.observaciones));
  row.append(versionCell, dateCell, statusCell, observationsCell);
  return row;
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
  initializeState(context);
  return context;
};

export default { init, render, validateDom };
