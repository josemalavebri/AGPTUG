import seguimientoService from "../../../services/revisionAcademica/seguimiento/seguimientoService.js";
import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";

const elementos = {
  contenido: "#seguimientoContenido",
  sinCiclo: "#sinCicloEmptyState",

  novedadesContainer: "#novedadesContainer",
  novedadesCount: "#novedadesCount",
  novedadesEmpty: "#novedadesEmptyState",

  revisionesBody: "#revisionesTableBody",
  revisionesEmpty: "#revisionesEmptyState",

  revisoresBody: "#revisoresTableBody",
  revisoresEmpty: "#revisoresEmptyState",
};

const select = (selector) => document.querySelector(selector);

const setText = (element, value) => {
  element.textContent = value ?? "";
};

const formatDate = (value) => {
  if (!value) return "--/--/----";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "--/--/----";

  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  }).format(date);
};

const createCell = (value, className = "") => {
  const cell = document.createElement("td");

  if (className) {
    cell.className = className;
  }

  setText(cell, value);

  return cell;
};

const createBadge = (text, className) => {
  const badge = document.createElement("span");

  badge.className = `badge ${className}`;
  setText(badge, text);

  return badge;
};

const getPrioridadClass = (prioridad) => {
  switch (prioridad?.toLowerCase()) {
    case "alta":
      return "bg-danger-subtle text-danger";

    case "media":
      return "bg-warning-subtle text-warning-emphasis";

    default:
      return "bg-secondary-subtle text-secondary";
  }
};

const getTipoClass = (tipo) => {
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
};

const renderNovedades = (novedades = []) => {
  const container = select(elementos.novedadesContainer);
  const emptyState = select(elementos.novedadesEmpty);

  container.replaceChildren();

  setText(select(elementos.novedadesCount), novedades.length);

  emptyState.classList.toggle("d-none", novedades.length > 0);

  novedades.forEach((novedad) => {
    const item = document.createElement("div");
    item.className = "px-3 py-3 border-bottom";

    const header = document.createElement("div");
    header.className = "d-flex justify-content-between align-items-start gap-2";

    const title = document.createElement("div");
    title.className = "fw-semibold small";

    setText(title, novedad.tituloPropuesta);

    const badge = createBadge(
      novedad.prioridad,
      getPrioridadClass(novedad.prioridad),
    );

    header.append(title, badge);

    const type = document.createElement("div");
    type.className = `small fw-semibold mt-2 ${getTipoClass(novedad.tipo)}`;

    setText(type, novedad.tipo);

    const description = document.createElement("p");
    description.className = "small text-muted mb-1 mt-1";

    setText(description, novedad.descripcion);

    const date = document.createElement("small");
    date.className = "text-muted";

    setText(date, formatDate(novedad.fecha));

    item.append(header, type, description, date);

    container.appendChild(item);
  });
};

const getEstadoRevisionClass = (estado) => {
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

const renderRevisiones = (revisiones = []) => {
  const tbody = select(elementos.revisionesBody);
  const emptyState = select(elementos.revisionesEmpty);

  tbody.replaceChildren();

  emptyState.classList.toggle("d-none", revisiones.length > 0);

  revisiones.forEach((revision) => {
    const row = document.createElement("tr");

    const title = createCell(revision.tituloPropuesta, "ps-3");
    title.classList.add("fw-semibold");

    const version = createCell(`V${revision.numeroVersion}`);

    const revisor = createCell(revision.revisor);

    const estado = document.createElement("td");
    estado.appendChild(
      createBadge(
        revision.estadoRevision,
        getEstadoRevisionClass(revision.estadoRevision),
      ),
    );

    const fecha = createCell(formatDate(revision.fechaRevision), "pe-3");

    row.append(title, version, revisor, estado, fecha);

    tbody.appendChild(row);
  });
};

const renderRevisores = (revisores = []) => {
  const tbody = select(elementos.revisoresBody);
  const emptyState = select(elementos.revisoresEmpty);

  tbody.replaceChildren();

  emptyState.classList.toggle("d-none", revisores.length > 0);

  revisores.forEach((revisor) => {
    const row = document.createElement("tr");

    const nombre = createCell(revisor.nombreCompleto, "ps-3");
    nombre.classList.add("fw-semibold");

    const total = createCell(revisor.totalAsignaciones, "text-center");
    const pendientes = createCell(revisor.revisionesPendientes, "text-center");
    const enProceso = createCell(revisor.revisionesEnProceso, "text-center");

    const estudiante = createCell(
      revisor.revisionesPendientesEstudiante,
      "text-center",
    );

    const finalizadas = createCell(
      revisor.revisionesFinalizadas,
      "text-center pe-3",
    );

    row.append(nombre, total, pendientes, enProceso, estudiante, finalizadas);

    tbody.appendChild(row);
  });
};

const renderSeguimiento = (data) => {
  const novedades = data.novedades ?? [];
  const revisiones = data.revisiones ?? [];
  const revisores = data.revisores ?? [];

  renderNovedades(novedades);
  renderRevisiones(revisiones);
  renderRevisores(revisores);
};

const loadSeguimiento = async () => {
  try {
    const response = await seguimientoService.get();

    if (!response) {
      throw new Error("La respuesta del seguimiento está vacía.");
    }

    const contenido = select(elementos.contenido);
    const sinCiclo = select(elementos.sinCiclo);

    // El backend devuelve las listas vacías cuando no hay ciclo vigente.
    const tieneCiclo =
      (response.novedades?.length ?? 0) > 0 ||
      (response.revisiones?.length ?? 0) > 0 ||
      (response.revisores?.length ?? 0) > 0;

    // Una respuesta vacía también puede ser válida si el ciclo no tiene actividad.
    // Por eso el ciclo se debe identificar explícitamente en el DTO si se quiere
    // distinguir ambos escenarios.
    contenido.classList.remove("d-none");
    sinCiclo.classList.add("d-none");

    renderSeguimiento(response);
  } catch (error) {
    console.error("Error al cargar el seguimiento de gestión:", error);

    alertUI.error(MESSAGES.ERROR.GENERIC);
  }
};

const init = () => {
  loadSeguimiento();
};

export default {
  init,
};
