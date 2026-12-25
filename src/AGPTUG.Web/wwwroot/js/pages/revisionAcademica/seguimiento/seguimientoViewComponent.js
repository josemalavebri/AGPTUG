// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => ({ dom, dependencies, onError, state: {} });

const initializeState = (context) => {
  context.state.elementos = {
    contenido: "#seguimientoContenido",
    sinCiclo: "#sinCicloEmptyState",
    novedadesContainer: "#novedadesContainer",
    novedadesCount: "#novedadesCount",
    novedadesEmpty: "#novedadesEmptyState",
    revisionesBody: "#revisionesTableBody",
    revisionesEmpty: "#revisionesEmptyState",
    revisoresBody: "#revisoresTableBody",
    revisoresEmpty: "#revisoresEmptyState"
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => Boolean(dom?.appRoot);
// ======================================================
// HELPERS INTERNOS
// ======================================================

const select = (context, selector) => {
  return context.dom.bySelector[selector];
};

const formatDate = (context, value) => {
  if (!value)
    return "--/--/----";
  const date = new Date(value);
  if (Number.isNaN(date.getTime()))
    return "--/--/----";
  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric"
  }).format(date);
};

const getPrioridadClass = (context, prioridad) => {
  switch (prioridad?.toLowerCase()) {
    case "alta":
      return "bg-danger-subtle text-danger";
    case "media":
      return "bg-warning-subtle text-warning-emphasis";
    default:
      return "bg-secondary-subtle text-secondary";
  }
  return true;
};

const getTipoClass = (context, tipo) => {
  switch (tipo?.toLowerCase()) {
    case "cambio de asignación":
      return "text-danger";
    case "sin revisor":
      return "text-warning-emphasis";
    case "pendiente de estudiante":
      return "text-info";
    default:
      return "text-secondary";
  }
  return true;
};

const getEstadoRevisionClass = (context, estado) => {
  const normalized = estado?.toLowerCase();
  if (normalized?.includes("aprobado")) {
    return "bg-success-subtle text-success";
  }
  if (normalized?.includes("rechazado")) {
    return "bg-danger-subtle text-danger";
  }
  if (normalized?.includes("proceso")) {
    return "bg-primary-subtle text-primary";
  }
  if (normalized?.includes("estudiante") || normalized?.includes("pendiente")) {
    return "bg-warning-subtle text-warning-emphasis";
  }
  return "bg-secondary-subtle text-secondary";
};
// ======================================================
// RENDERIZADO
// ======================================================

const setText = (context, element, value) => {
  element.textContent = value ?? "";
  return true;
};

const renderNovedades = (context, novedades = []) => {
  const container = select(context, context.state.elementos.novedadesContainer);
  const emptyState = select(context, context.state.elementos.novedadesEmpty);
  container.replaceChildren();
  setText(context, select(context, context.state.elementos.novedadesCount), novedades.length);
  emptyState.classList.toggle("d-none", novedades.length > 0);
  novedades.forEach((novedad) => {
    const item = context.dependencies.root.createElement("div");
    item.className = "px-3 py-3 border-bottom";
    const header = context.dependencies.root.createElement("div");
    header.className = "d-flex justify-content-between align-items-start gap-2";
    const title = context.dependencies.root.createElement("div");
    title.className = "fw-semibold small";
    setText(context, title, novedad.tituloPropuesta);
    const badge = createBadge(context, novedad.prioridad, getPrioridadClass(context, novedad.prioridad));
    header.append(title, badge);
    const type = context.dependencies.root.createElement("div");
    type.className = `small fw-semibold mt-2 ${getTipoClass(context, novedad.tipo)}`;
    setText(context, type, novedad.tipo);
    const description = context.dependencies.root.createElement("p");
    description.className = "small text-muted mb-1 mt-1";
    setText(context, description, novedad.descripcion);
    const date = context.dependencies.root.createElement("small");
    date.className = "text-muted";
    setText(context, date, formatDate(context, novedad.fecha));
    item.append(header, type, description, date);
    container.appendChild(item);
  });
};

const renderRevisiones = (context, revisiones = []) => {
  const tbody = select(context, context.state.elementos.revisionesBody);
  const emptyState = select(context, context.state.elementos.revisionesEmpty);
  tbody.replaceChildren();
  emptyState.classList.toggle("d-none", revisiones.length > 0);
  revisiones.forEach((revision) => {
    const row = context.dependencies.root.createElement("tr");
    const title = createCell(context, revision.tituloPropuesta, "ps-3");
    title.classList.add("fw-semibold");
    const version = createCell(context, `V${revision.numeroVersion}`);
    const revisor = createCell(context, revision.revisor);
    const estado = context.dependencies.root.createElement("td");
    estado.appendChild(createBadge(context, revision.estadoRevision, getEstadoRevisionClass(context, revision.estadoRevision)));
    const fecha = createCell(context, formatDate(context, revision.fechaRevision), "pe-3");
    row.append(title, version, revisor, estado, fecha);
    tbody.appendChild(row);
  });
};

const renderRevisores = (context, revisores = []) => {
  const tbody = select(context, context.state.elementos.revisoresBody);
  const emptyState = select(context, context.state.elementos.revisoresEmpty);
  tbody.replaceChildren();
  emptyState.classList.toggle("d-none", revisores.length > 0);
  revisores.forEach((revisor) => {
    const row = context.dependencies.root.createElement("tr");
    const nombre = createCell(context, revisor.nombreCompleto, "ps-3");
    nombre.classList.add("fw-semibold");
    const total = createCell(context, revisor.totalAsignaciones, "text-center");
    const pendientes = createCell(context, revisor.revisionesPendientes, "text-center");
    const enProceso = createCell(context, revisor.revisionesEnProceso, "text-center");
    const estudiante = createCell(context, revisor.revisionesPendientesEstudiante, "text-center");
    const finalizadas = createCell(context, revisor.revisionesFinalizadas, "text-center pe-3");
    row.append(nombre, total, pendientes, enProceso, estudiante, finalizadas);
    tbody.appendChild(row);
  });
};

const renderSeguimiento = (context, data) => {
  context.dom.bySelector["#seguimientoContenido"].classList.remove("d-none");
  context.dom.bySelector["#sinCicloEmptyState"].classList.add("d-none");
  const novedades = data.novedades ?? [];
  const revisiones = data.revisiones ?? [];
  const revisores = data.revisores ?? [];
  renderNovedades(context, novedades);
  renderRevisiones(context, revisiones);
  renderRevisores(context, revisores);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createCell = (context, value, className = "") => {
  const cell = context.dependencies.root.createElement("td");
  if (className) {
    cell.className = className;
  }
  setText(context, cell, value);
  return cell;
};

const createBadge = (context, text, className) => {
  const badge = context.dependencies.root.createElement("span");
  badge.className = `badge ${className}`;
  setText(context, badge, text);
  return badge;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!dom?.appRoot)
    return null;
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  return context;
};

export default { init, renderSeguimiento, validateDom };
