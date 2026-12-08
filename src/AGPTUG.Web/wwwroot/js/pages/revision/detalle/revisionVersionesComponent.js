const versionesContainer = document.querySelector("#versionesContainer");

let reviewStateElement = null;
let reviewActionsElement = null;
let startReviewButton = null;

const reviewStates = {
  Pendiente: {
    label: "Pendiente",
    className: "bg-secondary",
  },
  "En proceso": {
    label: "Pendiente",
    className: "bg-primary",
  },
  Cambio: {
    label: "Cambio solicitado",
    className: "bg-warning text-dark",
  },
  "Pendiente-Estudiante": {
    label: "Pendiente del estudiante",
    className: "bg-info text-dark",
  },
  Aprobado: {
    label: "Aprobado",
    className: "bg-success",
  },
  Rechazado: {
    label: "Rechazado",
    className: "bg-danger",
  },
};

const createElement = (tag, className, text) => {
  const element = document.createElement(tag);

  if (className) element.className = className;
  if (text !== undefined) element.textContent = text;

  return element;
};

const createDetail = (label, value) => {
  const container = createElement("div", "mb-3");

  const title = createElement("div", "small text-muted mb-1", label);
  const content = createElement("div", "text-break", value || "—");

  container.append(title, content);

  return container;
};

const createFormGroup = (labelText, control) => {
  const group = createElement("div", "mb-3");

  const label = createElement(
    "label",
    "form-label small fw-semibold",
    labelText,
  );

  group.append(label, control);

  return group;
};

const createInput = (name, value = "", type = "text") => {
  const input = createElement("input", "form-control form-control-sm");

  input.type = type;
  input.name = name;
  input.value = value ?? "";

  return input;
};

const createSelect = (name, options, selectedValue = "") => {
  const select = createElement("select", "form-select form-select-sm");

  select.name = name;

  options.forEach((option) => {
    const optionElement = createElement("option", "", option.label);

    optionElement.value = option.value;
    optionElement.selected = option.value === selectedValue;

    select.appendChild(optionElement);
  });

  return select;
};

const createResearchFieldsForm = (version) => {
  const container = createElement("div", "border rounded-3 p-3 mt-3 d-none");

  const heading = createElement(
    "h6",
    "fw-semibold mb-2",
    "Editar línea de investigación",
  );

  const description = createElement(
    "p",
    "small text-muted mb-3",
    "Puedes corregir la línea y sublínea de investigación de la propuesta.",
  );

  const form = createElement("form", "research-fields-form");

  const lineSelect = createSelect("lineaInvestigacion", [
    { label: "Seleccione una línea", value: "" },
    { label: "Desarrollo", value: "Desarrollo" },
    { label: "Investigación", value: "Investigación" },
  ]);

  const sublineSelect = createSelect(
    "sublineaInvestigacion",
    [
      { label: "Seleccione una sublínea", value: "" },
      {
        label: "Ingeniería de software",
        value: "Ingeniería de software",
      },
      {
        label: "Tecnologías de información",
        value: "Tecnologías de información",
      },
      {
        label: "Inteligencia artificial",
        value: "Inteligencia artificial",
      },
    ],
    version.sublineaInvestigacion || "",
  );

  form.append(
    createFormGroup("Línea de investigación", lineSelect),
    createFormGroup("Sublínea de investigación", sublineSelect),
  );

  const actions = createElement("div", "d-flex justify-content-end gap-2");

  const cancelButton = createElement(
    "button",
    "btn btn-light btn-sm",
    "Cancelar",
  );

  cancelButton.type = "button";

  cancelButton.addEventListener("click", () => {
    form.reset();
    sublineSelect.value = version.sublineaInvestigacion || "";
    container.classList.add("d-none");
  });

  const saveButton = createElement(
    "button",
    "btn btn-primary btn-sm",
    "Guardar cambios",
  );

  saveButton.type = "submit";

  actions.append(cancelButton, saveButton);
  form.appendChild(actions);

  form.addEventListener("submit", (event) => {
    event.preventDefault();

    if (!lineSelect.value || !sublineSelect.value) {
      return;
    }

    saveButton.disabled = true;
    saveButton.textContent = "Cambios preparados";

    lineSelect.disabled = true;
    sublineSelect.disabled = true;
  });

  container.append(heading, description, form);

  return container;
};

const updateReviewState = (state) => {
  const config = reviewStates[state];

  if (!config || !reviewStateElement) return;

  reviewStateElement.className = `badge ${config.className}`;
  reviewStateElement.textContent = config.label;

  if (state === "Pendiente") {
    startReviewButton?.classList.remove("d-none");
    reviewActionsElement?.classList.add("d-none");
    return;
  }

  if (state === "En proceso") {
    startReviewButton?.classList.add("d-none");
    reviewActionsElement?.classList.remove("d-none");
    return;
  }

  startReviewButton?.classList.add("d-none");
  reviewActionsElement?.classList.add("d-none");
};

const createReviewPanel = (version, estadoRevision, onReview) => {
  const panel = createElement("div", "border-top mt-4 pt-3");

  // Edición de línea y sublínea: aparece antes de la revisión.
  const editButton = createElement(
    "button",
    "btn btn-outline-secondary btn-sm w-100 mb-3",
  );

  editButton.type = "button";
  editButton.innerHTML =
    '<i class="bi bi-pencil-square me-1"></i> Editar línea y sublínea';

  const researchForm = createResearchFieldsForm(version);

  editButton.addEventListener("click", () => {
    researchForm.classList.toggle("d-none");
  });

  // Información de revisión.
  const header = createElement(
    "div",
    "d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3",
  );

  const title = createElement(
    "span",
    "fw-semibold small",
    "Revisión de la propuesta",
  );

  reviewStateElement = createElement("span");

  header.append(title, reviewStateElement);

  // Comenzar revisión.
  const startButton = createElement("button", "btn btn-primary btn-sm");

  startButton.type = "button";
  startButton.innerHTML =
    '<i class="bi bi-play-circle me-1"></i> Comenzar revisión';

  startReviewButton = startButton;

  startButton.addEventListener("click", () => {
    updateReviewState("En proceso");
  });

  // Acciones disponibles.
  const actions = createElement("div", "row g-2 d-none");

  reviewActionsElement = actions;

  const options = [
    {
      action: "Cambio",
      label: "Solicitar cambio de revisor",
      className: "btn-outline-warning",
      icon: "bi-pencil-square",
    },
    {
      action: "Pendiente-Estudiante",
      label: "Pendiente del estudiante",
      className: "btn-outline-info",
      icon: "bi-clock",
    },
    {
      action: "Aprobado",
      label: "Aprobar",
      className: "btn-outline-success",
      icon: "bi-check-circle",
    },
    {
      action: "Rechazado",
      label: "Rechazar",
      className: "btn-outline-danger",
      icon: "bi-x-circle",
    },
  ];

  options.forEach((option) => {
    const column = createElement("div", "col-md-6");

    const button = createElement(
      "button",
      `btn ${option.className} btn-sm w-100`,
    );

    button.type = "button";

    button.innerHTML = `<i class="bi ${option.icon} me-1"></i> ${option.label}`;

    button.addEventListener("click", () => {
      onReview?.({
        versionPropuestaId: version.id,
        numeroVersion: version.numeroVersion,
        action: option.action,
        label: option.label,
        version,
      });
    });

    column.appendChild(button);
    actions.appendChild(column);
  });

  panel.append(editButton, researchForm, header, startButton, actions);

  updateReviewState(estadoRevision || "Pendiente");

  return panel;
};

const createVersionCard = (version, estadoRevision, onReview) => {
  const card = createElement("div", "border rounded-3 p-3 h-100");

  const header = createElement(
    "div",
    "d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3",
  );

  const title = createElement(
    "h6",
    "fw-semibold mb-0",
    `Versión ${version.numeroVersion}`,
  );

  const status = createElement(
    "span",
    version.esActual ? "badge bg-success" : "badge bg-secondary",
    version.esActual ? "Actual" : "Anterior",
  );

  header.append(title, status);

  const detailButton = createElement(
    "button",
    "btn btn-sm btn-outline-secondary w-100",
  );

  const detailId = `versionDetail${version.id}`;

  detailButton.setAttribute("data-bs-toggle", "collapse");
  detailButton.setAttribute("data-bs-target", `#${detailId}`);
  detailButton.setAttribute("aria-expanded", "false");
  detailButton.setAttribute("aria-controls", detailId);

  detailButton.innerHTML =
    '<i class="bi bi-eye me-1"></i> Ver contenido completo';

  const detailCollapse = createElement("div", "collapse");
  detailCollapse.id = detailId;

  const detailContent = createElement("div", "pt-3");

  const fields = [
    ["Sublínea de investigación", version.sublineaInvestigacion],
    ["Título", version.titulo],
    ["Objetivo general", version.objetivoGeneral],
    ["Objetivos específicos", version.objetivosEspecificos],
    ["Alcance", version.alcance],
    ["Fecha de creación", formatDate(version.fechaCreacion)],
  ];

  fields.forEach(([label, value]) => {
    detailContent.appendChild(createDetail(label, value));
  });

  // Documento: visualización sin descarga real.
  const documentInfo = createElement(
    "div",
    "d-flex align-items-center justify-content-between gap-2 border rounded-3 p-2 mb-3",
  );

  const documentName = createElement(
    "span",
    "small text-break",
    version.documento || "No hay documento adjunto",
  );

  const downloadButton = createElement(
    "button",
    "btn btn-outline-secondary btn-sm flex-shrink-0",
  );

  downloadButton.type = "button";
  downloadButton.innerHTML = '<i class="bi bi-download me-1"></i> Descargar';

  downloadButton.disabled = !version.documento;
  downloadButton.title = "Descarga disponible próximamente";

  documentInfo.append(documentName, downloadButton);
  detailContent.appendChild(documentInfo);

  detailCollapse.appendChild(detailContent);

  detailCollapse.addEventListener("show.bs.collapse", () => {
    detailButton.innerHTML =
      '<i class="bi bi-eye-slash me-1"></i> Ocultar contenido';
  });

  detailCollapse.addEventListener("hide.bs.collapse", () => {
    detailButton.innerHTML =
      '<i class="bi bi-eye me-1"></i> Ver contenido completo';
  });

  card.append(header, detailButton, detailCollapse);

  if (version.numeroVersion === 1) {
    card.appendChild(createReviewPanel(version, estadoRevision, onReview));
  }

  return card;
};

const formatDate = (date) => {
  if (!date) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(date));
};

const render = (versiones = [], estadoRevision = "Pendiente", onReview) => {
  if (!versionesContainer) return;

  versionesContainer.replaceChildren();

  reviewStateElement = null;
  reviewActionsElement = null;
  startReviewButton = null;

  if (!versiones.length) {
    const message = createElement(
      "div",
      "col-12 text-muted small",
      "No hay versiones registradas.",
    );

    versionesContainer.appendChild(message);
    return;
  }

  const fragment = document.createDocumentFragment();

  versiones
    .slice()
    .sort((a, b) => a.numeroVersion - b.numeroVersion)
    .forEach((version) => {
      const column = createElement("div", "col-lg-6");

      column.appendChild(createVersionCard(version, estadoRevision, onReview));

      fragment.appendChild(column);
    });

  versionesContainer.appendChild(fragment);
};

const completeReview = (state) => {
  updateReviewState(state);
};

export default {
  render,
  completeReview,
};
