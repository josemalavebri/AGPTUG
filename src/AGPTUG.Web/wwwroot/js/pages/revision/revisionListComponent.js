const renderStudents = (estudiantes, container) => {
  container.replaceChildren();

  if (!estudiantes?.length) {
    const empty = document.createElement("span");
    empty.className = "text-muted small";
    empty.textContent = "Sin participantes";
    container.appendChild(empty);
    return;
  }

  estudiantes.forEach((estudiante) => {
    const item = document.createElement("div");
    item.className = "mb-2";

    const name = document.createElement("div");
    name.className = "small fw-medium";
    name.textContent = `${estudiante.nombres} ${estudiante.apellidos}`;

    const cedula = document.createElement("small");
    cedula.className = "text-muted";
    cedula.textContent = `CI: ${estudiante.cedula}`;

    item.append(name, cedula);
    container.appendChild(item);
  });
};

const getStatusClass = (estado) => {
  const classes = {
    Pendiente: "text-bg-secondary",
    "En proceso": "text-bg-primary",
    Cambio: "text-bg-warning",
    "Pendiente-Estudiante": "text-bg-info",
    Aprobado: "text-bg-success",
    Rechazado: "text-bg-danger",
    Asignado: "text-bg-success",
    "Pendiente-Cambio-Asignacion": "text-bg-warning",
  };

  return classes[estado] ?? "text-bg-secondary";
};

const createStatusBadge = (estado) => {
  const badge = document.createElement("span");

  badge.className = `badge ${getStatusClass(estado)}`;
  badge.textContent = estado || "Sin estado";

  return badge;
};

const formatDate = (fecha) => {
  if (!fecha) return "—";

  const date = new Date(fecha);

  if (Number.isNaN(date.getTime())) return "—";

  return date.toLocaleDateString("es-EC", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
};

const render = (revisiones) => {
  const tableBody = document.querySelector("#revisionTableBody");
  const emptyState = document.querySelector("#emptyState");
  const revisionCount = document.querySelector("#revisionCount");
  const template = document.querySelector("#revisionItemTemplate");

  if (!tableBody || !emptyState || !revisionCount || !template) {
    console.error(
      "No se encontraron los elementos necesarios para renderizar las revisiones.",
    );
    return;
  }

  tableBody.replaceChildren();

  const hasRevisiones = revisiones.length > 0;

  emptyState.classList.toggle("d-none", hasRevisiones);
  revisionCount.textContent = revisiones.length;

  if (!hasRevisiones) return;

  const fragment = document.createDocumentFragment();

  revisiones.forEach((revision) => {
    const row = template.content.firstElementChild.cloneNode(true);

    row.querySelector('[data-field="titulo"]').textContent = revision.titulo;

    row.querySelector('[data-field="numeroVersion"]').textContent =
      revision.numeroVersion;

    renderStudents(
      revision.estudiantes,
      row.querySelector('[data-field="estudiantes"]'),
    );

    row.querySelector('[data-field="fechaAsignacion"]').textContent =
      formatDate(revision.fechaAsignacion);

    row
      .querySelector('[data-field="estadoAsignacion"]')
      .appendChild(createStatusBadge(revision.estadoAsignacion));

    row
      .querySelector('[data-field="estadoRevision"]')
      .appendChild(createStatusBadge(revision.estadoRevision));

    const detalleLink = row.querySelector('[data-field="detalleLink"]');

    detalleLink.href = `/Revision/Detalle/${revision.asignacionId}`;

    fragment.appendChild(row);
  });

  tableBody.appendChild(fragment);
};

export default {
  render,
};
