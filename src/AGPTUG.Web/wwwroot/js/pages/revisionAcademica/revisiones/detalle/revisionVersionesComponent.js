// ======================================================
// IMPORTACIONES
// ======================================================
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
  return Boolean(dom && dom.versionesContainer);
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

const render = (context, versiones = []) => {
  if (!context.dom.versionesContainer)
    return;
  context.dom.versionesContainer.replaceChildren();
  if (!versiones.length) {
    const column = createElement(context, "div", "col-12");
    const empty = createElement(context, "div", "border rounded-3 text-center py-4");
    const icon = createElement(context, "i", "bi bi-folder2-open text-muted fs-3");
    const message = createElement(context, "p", "text-muted small mb-0 mt-2", "No hay versiones registradas.");
    empty.append(icon, message);
    column.appendChild(empty);
    context.dom.versionesContainer.appendChild(column);
    return;
  }
  const fragment = context.dependencies.root.createDocumentFragment();
  versiones.slice().sort((a, b) => a.numeroVersion - b.numeroVersion).forEach((version) => {
    const column = createElement(context, "div", "col-12 col-xl-6");
    column.appendChild(createVersionCard(context, version));
    fragment.appendChild(column);
  });
  context.dom.versionesContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createElement = (context, tag, className, text) => {
  const element = context.dependencies.root.createElement(tag);
  if (className)
    element.className = className;
  if (text !== undefined)
    element.textContent = text;
  return element;
};

const createField = (context, label, value, icon = null) => {
  const container = createElement(context, "div", "mb-3");
  const heading = createElement(context, "div", "small text-muted fw-semibold mb-1");
  if (icon) {
    const iconElement = createElement(context, "i", `bi ${icon} me-1`);
    heading.appendChild(iconElement);
  }
  heading.append(context.dependencies.root.createTextNode(label));
  const content = createElement(context, "div", "text-break", value || "—");
  container.append(heading, content);
  return container;
};

const createDocument = (context, version) => {
  const container = createElement(context, "div", "border rounded-3 p-3 mt-2");
  const header = createElement(context, "div", "d-flex align-items-center gap-2 mb-2");
  const iconContainer = createElement(context, "div", "bg-light rounded-2 p-2");
  const icon = createElement(context, "i", "bi bi-file-earmark-text fs-5");
  iconContainer.appendChild(icon);
  const information = createElement(context, "div", "flex-grow-1");
  const title = createElement(context, "div", "small fw-semibold", "Documento de la propuesta");
  const name = createElement(context, "div", "small text-muted text-break", version.documento || "No hay documento adjunto");
  information.append(title, name);
  header.append(iconContainer, information);
  container.appendChild(header);
  return container;
};

const createVersionCard = (context, version) => {
  const card = createElement(context, "div", "border rounded-3 h-100 overflow-hidden bg-white");
  const header = createElement(context, "div", "d-flex justify-content-between align-items-center p-3 border-bottom");
  const versionInformation = createElement(context, "div");
  const title = createElement(context, "h6", "fw-semibold mb-1", `Versión ${version.numeroVersion}`);
  const date = createElement(context, "small", "text-muted", formatDate(context, version.fechaCreacion));
  versionInformation.append(title, date);
  const status = createElement(context, "span", version.esActual ? "badge bg-success-subtle text-success border border-success-subtle" : "badge bg-light text-secondary border", version.esActual ? "Actual" : "Anterior");
  header.append(versionInformation, status);
  const body = createElement(context, "div", "p-3");
  const research = createElement(context, "div", "rounded-3 bg-light p-3 mb-3");
  const researchLabel = createElement(context, "div", "small text-muted fw-semibold mb-1", "Sublínea de investigación");
  const researchValue = createElement(context, "div", "fw-semibold text-break", version.sublineaInvestigacion || "—");
  research.append(researchLabel, researchValue);
  const fields = createElement(context, "div");
  fields.append(createField(context, "Título de la propuesta", version.titulo, "bi-card-heading"), createField(context, "Objetivo general", version.objetivoGeneral, "bi-bullseye"), createField(context, "Objetivos específicos", version.objetivosEspecificos, "bi-list-check"), createField(context, "Alcance", version.alcance, "bi-arrows-angle-expand"));
  body.append(research, fields, createDocument(context, version));
  card.append(header, body);
  return card;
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
  return context;
};

export default { init, render, validateDom };
