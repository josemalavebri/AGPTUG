const historialContainer = document.querySelector("#historialContainer");

const statusClasses = {
  Pendiente: "bg-secondary",
  "En proceso": "bg-primary",
  Cambio: "bg-warning text-dark",
  "Pendiente-Estudiante": "bg-info text-dark",
  Aprobado: "bg-success",
  Rechazado: "bg-danger",
};

const formatDate = (date) => {
  if (!date) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(date));
};

const createObservationList = (observaciones = []) => {
  const container = document.createElement("div");

  if (!observaciones.length) {
    const empty = document.createElement("span");
    empty.className = "text-muted small";
    empty.textContent = "Sin observaciones";

    container.appendChild(empty);
    return container;
  }

  observaciones.forEach((observacion) => {
    const item = document.createElement("div");
    item.className = "mb-2";

    const content = document.createElement("p");
    content.className = "mb-0 text-break";
    content.textContent = observacion.contenido;

    item.appendChild(content);
    container.appendChild(item);
  });

  return container;
};

const createHistoryRow = (revision) => {
  const row = document.createElement("tr");

  const versionCell = document.createElement("td");
  versionCell.textContent = `Versión ${revision.numeroVersion}`;

  const dateCell = document.createElement("td");
  dateCell.textContent = formatDate(revision.fechaRevision);

  const statusCell = document.createElement("td");

  const status = document.createElement("span");
  status.className = `badge ${
    statusClasses[revision.estadoRevision] ?? "bg-secondary"
  }`;
  status.textContent = revision.estadoRevision;

  statusCell.appendChild(status);

  const observationsCell = document.createElement("td");
  observationsCell.appendChild(createObservationList(revision.observaciones));

  row.append(versionCell, dateCell, statusCell, observationsCell);

  return row;
};

const render = (historial = []) => {
  if (!historialContainer) return;

  historialContainer.replaceChildren();

  if (!historial.length) {
    const row = document.createElement("tr");
    const cell = document.createElement("td");

    cell.colSpan = 4;
    cell.className = "text-center text-muted py-4";
    cell.textContent = "No hay revisiones registradas.";

    row.appendChild(cell);
    historialContainer.appendChild(row);

    return;
  }

  const fragment = document.createDocumentFragment();

  historial
    .slice()
    .sort((a, b) => new Date(b.fechaRevision) - new Date(a.fechaRevision))
    .forEach((revision) => {
      fragment.appendChild(createHistoryRow(revision));
    });

  historialContainer.appendChild(fragment);
};

export default { render };
