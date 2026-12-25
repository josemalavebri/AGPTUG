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
  context.state.modalInstance = null;
  context.state.estadoVigenciaClasses = {
    Vigente: "text-bg-success",
    "Por vencer": "text-bg-warning",
    Vencido: "text-bg-danger",
    "Sin ciclo vigente": "text-bg-secondary"
  };
  context.state.estadoRevisionClasses = {
    1: "text-bg-secondary",
    2: "text-bg-primary",
    3: "text-bg-warning",
    4: "text-bg-warning",
    5: "text-bg-success",
    6: "text-bg-danger"
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.modalElement);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const formatDate = (context, date) => {
  if (!date)
    return "No disponible";
  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(new Date(date));
};

const formatDateTime = (context, date) => {
  if (!date)
    return "No disponible";
  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  }).format(new Date(date));
};

const setBadge = (context, selector, value, classes) => {
  configureBadge(context, context.dom.bySelector[selector], value, classes);
  return true;
};

const configureBadge = (context, element, value, classes) => {
  if (!element)
    return;
  element.classList.remove("text-bg-success", "text-bg-warning", "text-bg-danger", "text-bg-secondary", "text-bg-primary", "text-bg-info");
  element.textContent = value ?? "No disponible";
  element.classList.add(classes[value] ?? "text-bg-secondary");
};

const initializeModal = (context) => {
  if (!context.dom.modalElement)
    return false;
  if (!context.dependencies.browser.bootstrap?.Modal) {
    return false;
  }
  context.state.modalInstance = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.modalElement);
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const setText = (context, selector, value, fallback = "No disponible") => {
  const element = context.dom.bySelector[selector];
  if (element) {
    element.textContent = value ?? fallback;
  }
  return true;
};

const renderCiclos = (context, ciclos = []) => {
  const container = context.dom.ciclosVigenciaContainerElement;
  if (!container)
    return;
  container.replaceChildren();
  if (!ciclos.length) {
    container.append(createElement(context, "p", "text-muted small mb-0", "No hay ciclos de vigencia registrados."));
    return;
  }
  ciclos.forEach((ciclo) => {
    const card = createElement(context, "div", "col-md-4");
    const content = createElement(context, "div", "border rounded p-3 h-100");
    const header = createElement(context, "div", "d-flex align-items-center justify-content-between gap-2 mb-2");
    header.append(createElement(context, "span", "fw-semibold small", ciclo.nombre));
    if (ciclo.esCicloVigente) {
      const badge = createElement(context, "span", "badge text-bg-success", "Actual");
      header.append(badge);
    }
    const dates = createElement(context, "div", "small text-muted");
    dates.append(createElement(context, "div", "", `Inicio: ${formatDate(context, ciclo.fechaInicio)}`), createElement(context, "div", "", `Fin: ${formatDate(context, ciclo.fechaFin)}`));
    content.append(header, dates);
    card.append(content);
    container.append(card);
  });
};

const renderObservaciones = (context, observaciones = []) => {
  const container = createElement(context, "div", "mt-3");
  const title = createElement(context, "h6", "small fw-semibold mb-2", "Observaciones");
  container.append(title);
  if (!observaciones.length) {
    container.append(createElement(context, "p", "text-muted small mb-0", "No hay observaciones registradas."));
    return container;
  }
  const list = createElement(context, "div", "d-flex flex-column gap-2");
  observaciones.forEach((observacion) => {
    const item = createElement(context, "div", "border-start border-3 ps-3 py-1");
    item.append(createElement(context, "p", "small mb-1", observacion.contenido), createElement(context, "span", "text-muted", formatDateTime(context, observacion.fechaObservacion)));
    list.append(item);
  });
  container.append(list);
  return container;
};

const renderRevisiones = (context, revisiones = []) => {
  const container = createElement(context, "div", "mt-3");
  container.append(createElement(context, "h6", "small fw-semibold mb-2", `Historial de revisiones (${revisiones.length})`));
  if (!revisiones.length) {
    container.append(createElement(context, "p", "text-muted small mb-0", "Esta versión no tiene revisiones registradas."));
    return container;
  }
  const accordion = createElement(context, "div", "accordion accordion-flush border rounded");
  revisiones.forEach((revision) => {
    const item = createElement(context, "div", "accordion-item");
    const header = createElement(context, "h2", "accordion-header");
    const button = createElement(context, "button", "accordion-button collapsed py-3");
    button.type = "button";
    button.dataset.bsToggle = "collapse";
    button.dataset.bsTarget = `#revision-${revision.id}`;
    button.setAttribute("aria-expanded", "false");
    const headerContent = createElement(context, "div", "d-flex flex-column flex-md-row align-items-md-center gap-2 w-100 pe-3");
    const status = createElement(context, "span", `badge ${context.state.estadoRevisionClasses[revision.estadoRevisionId] ?? "text-bg-secondary"}`, revision.estadoRevision ?? "Sin estado");
    const reviewer = createElement(context, "span", "small text-muted", revision.revisor ?? "Sin revisor");
    const date = createElement(context, "span", "small text-muted ms-md-auto", formatDateTime(context, revision.fechaRevision));
    headerContent.append(status, reviewer, date);
    button.append(headerContent);
    header.append(button);
    const collapse = createElement(context, "div", "accordion-collapse collapse");
    collapse.id = `revision-${revision.id}`;
    collapse.dataset.bsParent = `#versionRevisionAccordion-${revision.versionPropuestaId ?? revision.id}`;
    const body = createElement(context, "div", "accordion-body");
    body.append(createElement(context, "p", "small mb-2", `Revisión registrada: ${formatDateTime(context, revision.fechaRevision)}`), renderObservaciones(context, revision.observaciones ?? []));
    collapse.append(body);
    item.append(header, collapse);
    accordion.append(item);
  });
  container.append(accordion);
  return container;
};

const renderVersion = (context, version) => {
  const card = createElement(context, "div", "card border mb-3");
  const header = createElement(context, "div", "card-header bg-body-tertiary d-flex justify-content-between align-items-center flex-wrap gap-2");
  header.append(createElement(context, "h6", "mb-0 fw-semibold", `Versión ${version.numeroVersion}`));
  if (version.esActual) {
    header.append(createElement(context, "span", "badge text-bg-primary", "Versión actual"));
  }
  const body = createElement(context, "div", "card-body");
  const details = createElement(context, "div", "row g-3");
  const fields = [
    ["Título", version.titulo],
    ["Objetivo general", version.objetivoGeneral],
    ["Objetivos específicos", version.objetivosEspecificos],
    ["Alcance", version.alcance],
    [
      "Docente auspiciante",
      version.tieneDocenteAuspiciante ? version.docenteAuspicia : "No tiene docente auspiciante",
    ],
    [
      "Proyecto FCI",
      version.esProyectoFci ? (version.nombreFci ?? "Sí") : "No",
    ],
    ["Fecha de creación", formatDateTime(context, version.fechaCreacion)],
  ];
  fields.forEach(([label, value]) => {
    const column = createElement(context, "div", "col-md-6");
    column.append(createElement(context, "div", "small text-muted mb-1", label), createElement(context, "div", "small fw-medium", value ?? "No disponible"));
    details.append(column);
  });
  body.append(details);
  body.append(renderRevisiones(context, version.revisiones ?? []));
  card.append(header, body);
  return card;
};

const renderVersiones = (context, propuesta) => {
  const container = createElement(context, "div", "mt-3");
  const versiones = propuesta.versiones ?? [];
  container.append(createElement(context, "h6", "fw-semibold mb-3", `Versiones de la propuesta (${versiones.length})`));
  if (!versiones.length) {
    container.append(createElement(context, "p", "text-muted small", "No hay versiones registradas."));
    return container;
  }
  versiones.slice().sort((a, b) => a.numeroVersion - b.numeroVersion).forEach((version) => {
    container.append(renderVersion(context, version));
  });
  return container;
};

const renderPropuesta = (context, propuesta, tituloSeccion) => {
  const container = createElement(context, "div", "border rounded p-3 mb-3");
  const header = createElement(context, "div", "d-flex align-items-center justify-content-between flex-wrap gap-2 mb-3");
  header.append(createElement(context, "h6", "fw-semibold mb-0", tituloSeccion), createElement(context, "span", "badge text-bg-light border", `Propuesta #${propuesta.id}`));
  const versiones = propuesta.versiones ?? [];
  const versionActual = versiones.find((version) => version.esActual);
  const versionPrincipal = versionActual ?? versiones[0];
  const summary = createElement(context, "div", "row g-3");
  const fields = [
    ["Título", versionPrincipal?.titulo],
    ["Ciclo académico", propuesta.cicloAcademico],
    ["Fecha de registro", formatDate(context, propuesta.fechaRegistro)],
    ["Estado", propuesta.activo ? "Activa" : "Inactiva"],
  ];
  fields.forEach(([label, value]) => {
    const column = createElement(context, "div", "col-md-6");
    column.append(createElement(context, "div", "small text-muted mb-1", label), createElement(context, "div", "small fw-medium", value ?? "No disponible"));
    summary.append(column);
  });
  container.append(header, summary);
  container.append(renderVersiones(context, propuesta));
  return container;
};

const renderPropuestaOriginal = (context, propuesta) => {
  const container = context.dom.propuestaOriginalContainerElement;
  if (!container)
    return;
  container.replaceChildren();
  if (!propuesta) {
    container.append(createElement(context, "p", "text-muted small", "No se encontró la propuesta de origen."));
    return;
  }
  container.append(renderPropuesta(context, propuesta, "Propuesta de origen"));
};

const renderPropuestasDerivadas = (context, propuestas = []) => {
  const container = context.dom.propuestasDerivadasContainerElement;
  const count = context.dom.propuestasDerivadasCountElement;
  const emptyState = context.dom.propuestasDerivadasEmptyElement;
  if (!container)
    return;
  container.replaceChildren();
  if (count) {
    count.textContent = propuestas.length;
  }
  if (emptyState) {
    emptyState.classList.toggle("d-none", propuestas.length > 0);
  }
  propuestas.forEach((propuesta, index) => {
    container.append(renderPropuesta(context, propuesta, `Propuesta relacionada ${index + 1}`));
  });
};

const renderDetail = (context, piloto) => {
  if (!piloto)
    return;
  setText(context, "#pilotoDetalleSubtitle", `Piloto #${piloto.id}`);
  setText(context, "#detalleCicloInicio", piloto.cicloInicio);
  setText(context, "#detalleFechaCreacion", formatDateTime(context, piloto.fechaCreacion));
  setBadge(context, "#detalleActivo", piloto.activo ? "Activo" : "Inactivo", {
    Activo: "text-bg-success",
    Inactivo: "text-bg-secondary"
  });
  setBadge(context, "#detalleVigencia", piloto.estadoVigencia, context.state.estadoVigenciaClasses);
  renderCiclos(context, piloto.ciclosVigencia ?? []);
  renderPropuestaOriginal(context, piloto.propuestaOriginal);
  renderPropuestasDerivadas(context, piloto.propuestasDerivadas ?? []);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createElement = (context, tag, className = "", text = null) => {
  const element = context.dependencies.root.createElement(tag);
  if (className) {
    element.className = className;
  }
  if (text !== null && text !== undefined) {
    element.textContent = text;
  }
  return element;
};

const open = (context, piloto) => {
  if (!context.state.modalInstance) {
    initializeModal(context);
  }
  if (!context.state.modalInstance)
    return;
  renderDetail(context, piloto);
  context.state.modalInstance.show();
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

export default { init, initializeModal, open, validateDom };
