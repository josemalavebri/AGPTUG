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
const createObservation = (observacion) => {
  const container = document.createElement("div");
  container.className = "border-start border-3 ps-3 py-2 mb-2";

  const content = document.createElement("p");
  content.className = "mb-1 text-break";
  content.textContent = observacion.contenido;

  const date = document.createElement("small");
  date.className = "text-muted";
  date.textContent = formatDate(observacion.fechaObservacion);

  container.append(content, date);

  return container;
};

const createHistoryCard = (revision) => {
  const card = document.createElement("div");
  card.className = "border rounded-3 p-3 mb-3";

  const header = document.createElement("div");
  header.className =
    "d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3";

  const title = document.createElement("h6");
  title.className = "fw-semibold mb-0";
  title.textContent = `Versión ${revision.numeroVersion}`;

  const status = document.createElement("span");
  status.className = `badge ${statusClasses[revision.estadoRevision] ?? "bg-secondary"}`;
  status.textContent = revision.estadoRevision;

  header.append(title, status);

  const date = document.createElement("p");
  date.className = "small text-muted mb-3";
  date.textContent = `Fecha de revisión: ${formatDate(revision.fechaRevision)}`;

  const observationsTitle = document.createElement("div");
  observationsTitle.className = "small fw-semibold mb-2";
  observationsTitle.textContent = "Observaciones";

  const observationsContainer = document.createElement("div");

  if (revision.observaciones?.length) {
    revision.observaciones.forEach((observacion) => {
      observationsContainer.appendChild(createObservation(observacion));
    });
  } else {
    const empty = document.createElement("p");
    empty.className = "small text-muted mb-0";
    empty.textContent = "No hay observaciones registradas.";

    observationsContainer.appendChild(empty);
  }

  card.append(header, date, observationsTitle, observationsContainer);

  return card;
};

const render = (historial = []) => {
  historialContainer.replaceChildren();

  if (!historial.length) {
    const message = document.createElement("div");
    message.className = "text-muted small";
    message.textContent = "No hay revisiones registradas.";

    historialContainer.appendChild(message);
    return;
  }

  const fragment = document.createDocumentFragment();

  historial
    .slice()
    .sort((a, b) => new Date(b.fechaRevision) - new Date(a.fechaRevision))
    .forEach((revision) => {
      fragment.appendChild(createHistoryCard(revision));
    });

  historialContainer.appendChild(fragment);
};

export default { render };
