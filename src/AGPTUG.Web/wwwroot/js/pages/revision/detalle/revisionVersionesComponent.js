const versionesContainer = document.querySelector("#versionesContainer");

const createElement = (tag, className, text) => {
  const element = document.createElement(tag);

  if (className) element.className = className;
  if (text !== undefined) element.textContent = text;

  return element;
};

const formatDate = (date) => {
  if (!date) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(date));
};

const createField = (label, value, icon = null) => {
  const container = createElement("div", "mb-3");

  const heading = createElement("div", "small text-muted fw-semibold mb-1");

  if (icon) {
    const iconElement = createElement("i", `bi ${icon} me-1`);
    heading.appendChild(iconElement);
  }

  heading.append(document.createTextNode(label));

  const content = createElement("div", "text-break", value || "—");

  container.append(heading, content);

  return container;
};

const createDocument = (version) => {
  const container = createElement("div", "border rounded-3 p-3 mt-2");

  const header = createElement("div", "d-flex align-items-center gap-2 mb-2");

  const iconContainer = createElement("div", "bg-light rounded-2 p-2");

  const icon = createElement("i", "bi bi-file-earmark-text fs-5");
  iconContainer.appendChild(icon);

  const information = createElement("div", "flex-grow-1");

  const title = createElement(
    "div",
    "small fw-semibold",
    "Documento de la propuesta",
  );

  const name = createElement(
    "div",
    "small text-muted text-break",
    version.documento || "No hay documento adjunto",
  );

  information.append(title, name);
  header.append(iconContainer, information);

  container.appendChild(header);

  return container;
};

const createVersionCard = (version) => {
  const card = createElement(
    "div",
    "border rounded-3 h-100 overflow-hidden bg-white",
  );

  // Encabezado de la versión.
  const header = createElement(
    "div",
    "d-flex justify-content-between align-items-center p-3 border-bottom",
  );

  const versionInformation = createElement("div");

  const title = createElement(
    "h6",
    "fw-semibold mb-1",
    `Versión ${version.numeroVersion}`,
  );

  const date = createElement(
    "small",
    "text-muted",
    formatDate(version.fechaCreacion),
  );

  versionInformation.append(title, date);

  const status = createElement(
    "span",
    version.esActual
      ? "badge bg-success-subtle text-success border border-success-subtle"
      : "badge bg-light text-secondary border",
    version.esActual ? "Actual" : "Anterior",
  );

  header.append(versionInformation, status);

  // Contenido académico.
  const body = createElement("div", "p-3");

  const research = createElement("div", "rounded-3 bg-light p-3 mb-3");

  const researchLabel = createElement(
    "div",
    "small text-muted fw-semibold mb-1",
    "Sublínea de investigación",
  );

  const researchValue = createElement(
    "div",
    "fw-semibold text-break",
    version.sublineaInvestigacion || "—",
  );

  research.append(researchLabel, researchValue);

  const fields = createElement("div");

  fields.append(
    createField("Título de la propuesta", version.titulo, "bi-card-heading"),
    createField("Objetivo general", version.objetivoGeneral, "bi-bullseye"),
    createField(
      "Objetivos específicos",
      version.objetivosEspecificos,
      "bi-list-check",
    ),
    createField("Alcance", version.alcance, "bi-arrows-angle-expand"),
  );

  body.append(research, fields, createDocument(version));

  card.append(header, body);

  return card;
};

const render = (versiones = []) => {
  if (!versionesContainer) return;

  versionesContainer.replaceChildren();

  if (!versiones.length) {
    const column = createElement("div", "col-12");

    const empty = createElement("div", "border rounded-3 text-center py-4");

    const icon = createElement("i", "bi bi-folder2-open text-muted fs-3");

    const message = createElement(
      "p",
      "text-muted small mb-0 mt-2",
      "No hay versiones registradas.",
    );

    empty.append(icon, message);
    column.appendChild(empty);
    versionesContainer.appendChild(column);

    return;
  }

  const fragment = document.createDocumentFragment();

  versiones
    .slice()
    .sort((a, b) => a.numeroVersion - b.numeroVersion)
    .forEach((version) => {
      const column = createElement("div", "col-12 col-xl-6");

      column.appendChild(createVersionCard(version));

      fragment.appendChild(column);
    });

  versionesContainer.appendChild(fragment);
};

export default {
  render,
};
