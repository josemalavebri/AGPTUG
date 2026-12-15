const modalElement = document.querySelector("#pilotoDetalleModal");

let modalInstance = null;

const setText = (selector, value, fallback = "No disponible") => {
  const element = document.querySelector(selector);

  if (element) {
    element.textContent = value ?? fallback;
  }
};

const createElement = (tag, className = "", text = null) => {
  const element = document.createElement(tag);

  if (className) {
    element.className = className;
  }

  if (text !== null && text !== undefined) {
    element.textContent = text;
  }

  return element;
};

const formatDate = (date) => {
  if (!date) return "No disponible";

  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  }).format(new Date(date));
};

const formatDateTime = (date) => {
  if (!date) return "No disponible";

  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  }).format(new Date(date));
};

const configureBadge = (element, value, classes) => {
  if (!element) return;

  element.classList.remove(
    "text-bg-success",
    "text-bg-warning",
    "text-bg-danger",
    "text-bg-secondary",
    "text-bg-primary",
    "text-bg-info",
  );

  element.textContent = value ?? "No disponible";
  element.classList.add(classes[value] ?? "text-bg-secondary");
};

const setBadge = (selector, value, classes) => {
  configureBadge(document.querySelector(selector), value, classes);
};

const estadoVigenciaClasses = {
  Vigente: "text-bg-success",
  "Por vencer": "text-bg-warning",
  Vencido: "text-bg-danger",
  "Sin ciclo vigente": "text-bg-secondary",
};

const estadoRevisionClasses = {
  1: "text-bg-secondary",
  2: "text-bg-primary",
  3: "text-bg-warning",
  4: "text-bg-warning",
  5: "text-bg-success",
  6: "text-bg-danger",
};

const renderCiclos = (ciclos = []) => {
  const container = document.querySelector("#ciclosVigenciaContainer");

  if (!container) return;

  container.replaceChildren();

  if (!ciclos.length) {
    container.append(
      createElement(
        "p",
        "text-muted small mb-0",
        "No hay ciclos de vigencia registrados.",
      ),
    );
    return;
  }

  ciclos.forEach((ciclo) => {
    const card = createElement("div", "col-md-4");

    const content = createElement("div", "border rounded p-3 h-100");

    const header = createElement(
      "div",
      "d-flex align-items-center justify-content-between gap-2 mb-2",
    );

    header.append(createElement("span", "fw-semibold small", ciclo.nombre));

    if (ciclo.esCicloVigente) {
      const badge = createElement("span", "badge text-bg-success", "Actual");

      header.append(badge);
    }

    const dates = createElement("div", "small text-muted");

    dates.append(
      createElement("div", "", `Inicio: ${formatDate(ciclo.fechaInicio)}`),
      createElement("div", "", `Fin: ${formatDate(ciclo.fechaFin)}`),
    );

    content.append(header, dates);
    card.append(content);
    container.append(card);
  });
};

const renderObservaciones = (observaciones = []) => {
  const container = createElement("div", "mt-3");

  const title = createElement("h6", "small fw-semibold mb-2", "Observaciones");

  container.append(title);

  if (!observaciones.length) {
    container.append(
      createElement(
        "p",
        "text-muted small mb-0",
        "No hay observaciones registradas.",
      ),
    );

    return container;
  }

  const list = createElement("div", "d-flex flex-column gap-2");

  observaciones.forEach((observacion) => {
    const item = createElement("div", "border-start border-3 ps-3 py-1");

    item.append(
      createElement("p", "small mb-1", observacion.contenido),
      createElement(
        "span",
        "text-muted",
        formatDateTime(observacion.fechaObservacion),
      ),
    );

    list.append(item);
  });

  container.append(list);

  return container;
};

const renderRevisiones = (revisiones = []) => {
  const container = createElement("div", "mt-3");

  container.append(
    createElement(
      "h6",
      "small fw-semibold mb-2",
      `Historial de revisiones (${revisiones.length})`,
    ),
  );

  if (!revisiones.length) {
    container.append(
      createElement(
        "p",
        "text-muted small mb-0",
        "Esta versión no tiene revisiones registradas.",
      ),
    );

    return container;
  }

  const accordion = createElement(
    "div",
    "accordion accordion-flush border rounded",
  );

  revisiones.forEach((revision) => {
    const item = createElement("div", "accordion-item");

    const header = createElement("h2", "accordion-header");

    const button = createElement("button", "accordion-button collapsed py-3");

    button.type = "button";
    button.dataset.bsToggle = "collapse";
    button.dataset.bsTarget = `#revision-${revision.id}`;
    button.setAttribute("aria-expanded", "false");

    const headerContent = createElement(
      "div",
      "d-flex flex-column flex-md-row align-items-md-center gap-2 w-100 pe-3",
    );

    const status = createElement(
      "span",
      `badge ${estadoRevisionClasses[revision.estadoRevisionId] ?? "text-bg-secondary"}`,
      revision.estadoRevision ?? "Sin estado",
    );

    const reviewer = createElement(
      "span",
      "small text-muted",
      revision.revisor ?? "Sin revisor",
    );

    const date = createElement(
      "span",
      "small text-muted ms-md-auto",
      formatDateTime(revision.fechaRevision),
    );

    headerContent.append(status, reviewer, date);
    button.append(headerContent);
    header.append(button);

    const collapse = createElement("div", "accordion-collapse collapse");

    collapse.id = `revision-${revision.id}`;
    collapse.dataset.bsParent = `#versionRevisionAccordion-${revision.versionPropuestaId ?? revision.id}`;

    const body = createElement("div", "accordion-body");

    body.append(
      createElement(
        "p",
        "small mb-2",
        `Revisión registrada: ${formatDateTime(revision.fechaRevision)}`,
      ),
      renderObservaciones(revision.observaciones ?? []),
    );

    collapse.append(body);
    item.append(header, collapse);
    accordion.append(item);
  });

  container.append(accordion);

  return container;
};

const renderVersion = (version) => {
  const card = createElement("div", "card border mb-3");

  const header = createElement(
    "div",
    "card-header bg-body-tertiary d-flex justify-content-between align-items-center flex-wrap gap-2",
  );

  header.append(
    createElement("h6", "mb-0 fw-semibold", `Versión ${version.numeroVersion}`),
  );

  if (version.esActual) {
    header.append(
      createElement("span", "badge text-bg-primary", "Versión actual"),
    );
  }

  const body = createElement("div", "card-body");

  const details = createElement("div", "row g-3");

  const fields = [
    ["Título", version.titulo],
    ["Objetivo general", version.objetivoGeneral],
    ["Objetivos específicos", version.objetivosEspecificos],
    ["Alcance", version.alcance],
    [
      "Docente auspiciante",
      version.tieneDocenteAuspiciante
        ? version.docenteAuspicia
        : "No tiene docente auspiciante",
    ],
    [
      "Proyecto FCI",
      version.esProyectoFci ? (version.nombreFci ?? "Sí") : "No",
    ],
    ["Fecha de creación", formatDateTime(version.fechaCreacion)],
  ];

  fields.forEach(([label, value]) => {
    const column = createElement("div", "col-md-6");

    column.append(
      createElement("div", "small text-muted mb-1", label),
      createElement("div", "small fw-medium", value ?? "No disponible"),
    );

    details.append(column);
  });

  body.append(details);

  // Las revisiones se muestran en cualquier versión que las tenga.
  body.append(renderRevisiones(version.revisiones ?? []));

  card.append(header, body);

  return card;
};

const renderVersiones = (propuesta) => {
  const container = createElement("div", "mt-3");

  const versiones = propuesta.versiones ?? [];

  container.append(
    createElement(
      "h6",
      "fw-semibold mb-3",
      `Versiones de la propuesta (${versiones.length})`,
    ),
  );

  if (!versiones.length) {
    container.append(
      createElement("p", "text-muted small", "No hay versiones registradas."),
    );

    return container;
  }

  versiones
    .slice()
    .sort((a, b) => a.numeroVersion - b.numeroVersion)
    .forEach((version) => {
      container.append(renderVersion(version));
    });

  return container;
};

const renderPropuesta = (propuesta, tituloSeccion) => {
  const container = createElement("div", "border rounded p-3 mb-3");

  const header = createElement(
    "div",
    "d-flex align-items-center justify-content-between flex-wrap gap-2 mb-3",
  );

  header.append(
    createElement("h6", "fw-semibold mb-0", tituloSeccion),
    createElement(
      "span",
      "badge text-bg-light border",
      `Propuesta #${propuesta.id}`,
    ),
  );

  const versiones = propuesta.versiones ?? [];

  const versionActual = versiones.find((version) => version.esActual);
  const versionPrincipal = versionActual ?? versiones[0];

  const summary = createElement("div", "row g-3");

  const fields = [
    ["Título", versionPrincipal?.titulo],
    ["Ciclo académico", propuesta.cicloAcademico],
    ["Fecha de registro", formatDate(propuesta.fechaRegistro)],
    ["Estado", propuesta.activo ? "Activa" : "Inactiva"],
  ];

  fields.forEach(([label, value]) => {
    const column = createElement("div", "col-md-6");

    column.append(
      createElement("div", "small text-muted mb-1", label),
      createElement("div", "small fw-medium", value ?? "No disponible"),
    );

    summary.append(column);
  });

  container.append(header, summary);
  container.append(renderVersiones(propuesta));

  return container;
};

const renderPropuestaOriginal = (propuesta) => {
  const container = document.querySelector("#propuestaOriginalContainer");

  if (!container) return;

  container.replaceChildren();

  if (!propuesta) {
    container.append(
      createElement(
        "p",
        "text-muted small",
        "No se encontró la propuesta de origen.",
      ),
    );
    return;
  }

  container.append(renderPropuesta(propuesta, "Propuesta de origen"));
};

const renderPropuestasDerivadas = (propuestas = []) => {
  const container = document.querySelector("#propuestasDerivadasContainer");

  const count = document.querySelector("#propuestasDerivadasCount");

  const emptyState = document.querySelector("#propuestasDerivadasEmpty");

  if (!container) return;

  container.replaceChildren();

  if (count) {
    count.textContent = propuestas.length;
  }

  if (emptyState) {
    emptyState.classList.toggle("d-none", propuestas.length > 0);
  }

  propuestas.forEach((propuesta, index) => {
    container.append(
      renderPropuesta(propuesta, `Propuesta relacionada ${index + 1}`),
    );
  });
};

const renderDetail = (piloto) => {
  if (!piloto) return;

  setText("#pilotoDetalleSubtitle", `Piloto #${piloto.id}`);
  setText("#detalleCicloInicio", piloto.cicloInicio);
  setText("#detalleFechaCreacion", formatDateTime(piloto.fechaCreacion));

  setBadge("#detalleActivo", piloto.activo ? "Activo" : "Inactivo", {
    Activo: "text-bg-success",
    Inactivo: "text-bg-secondary",
  });

  setBadge("#detalleVigencia", piloto.estadoVigencia, estadoVigenciaClasses);

  renderCiclos(piloto.ciclosVigencia ?? []);
  renderPropuestaOriginal(piloto.propuestaOriginal);
  renderPropuestasDerivadas(piloto.propuestasDerivadas ?? []);
};

const initializeModal = () => {
  if (!modalElement) return;

  if (!window.bootstrap?.Modal) {
    console.error("Bootstrap Modal no está disponible.");
    return;
  }

  modalInstance = bootstrap.Modal.getOrCreateInstance(modalElement);
};

const open = (piloto) => {
  if (!modalInstance) {
    initializeModal();
  }

  if (!modalInstance) return;

  renderDetail(piloto);
  modalInstance.show();
};

export default {
  initializeModal,
  open,
};
