// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../../infrastructure/errors.js";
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
  return Boolean(dom && dom.propuestasContainer && dom.propuestaTemplate && dom.propuestasCount) &&
    Boolean(dom.propuestaTemplate?.content?.firstElementChild);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const setContent = (context, container, selector, value) => {
  const element = container.querySelector(selector);
  if (element) {
    element.textContent = value ?? "";
  }
  return true;
};

const showMessage = (context, message) => {
  if (!context.dom.propuestasContainer)
    return;
  context.dom.propuestasContainer.replaceChildren();
  updateCount(context, 0);
  if (!context.dom.emptyStateContainer)
    return;
  context.dom.emptyStateContainer.replaceChildren();
  const messageElement = context.dependencies.root.createElement("div");
  messageElement.className = "text-center text-muted py-5";
  messageElement.textContent = message;
  context.dom.emptyStateContainer.appendChild(messageElement);
  context.dom.emptyStateContainer.classList.remove("d-none");
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderParticipantes = (context, container, participantes = []) => {
  const participantesContainer = container.querySelector(".propuesta-participantes");
  if (!participantesContainer)
    return;
  participantesContainer.replaceChildren();
  if (!Array.isArray(participantes) || participantes.length === 0) {
    const empty = context.dependencies.root.createElement("span");
    empty.className = "text-muted small";
    empty.textContent = "Sin participantes";
    participantesContainer.appendChild(empty);
    return;
  }
  participantes.forEach((participante) => {
    const nombre = context.dependencies.root.createElement("div");
    nombre.className = "small";
    nombre.textContent = `${participante.nombres ?? ""} ${participante.apellidos ?? ""}`.trim();
    participantesContainer.appendChild(nombre);
  });
};

const renderPilotoAntecedente = (context, container, tieneAntecedentePiloto) => {
  const element = container.querySelector(".propuesta-piloto-antecedente");
  if (!element)
    return;
  element.className = "propuesta-piloto-antecedente badge";
  if (tieneAntecedentePiloto) {
    element.classList.add("text-bg-info");
    element.textContent = "Con piloto";
  }
  else {
    element.classList.add("text-bg-light", "border");
    element.textContent = "Sin piloto";
  }
};

const renderVigencia = (context, container, vigente) => {
  const element = container.querySelector(".propuesta-vigencia");
  if (!element)
    return;
  element.className = "propuesta-vigencia badge";
  if (vigente) {
    element.classList.add("text-bg-success");
    element.textContent = "Vigente";
  }
  else {
    element.classList.add("text-bg-secondary");
    element.textContent = "No vigente";
  }
};

const renderEmptyState = (context, message = "No se encontraron propuestas.") => {
  if (!context.dom.emptyStateContainer)
    return;
  context.dom.emptyStateContainer.replaceChildren(context.dependencies.emptyStateUI.createEmptyState({
    icon: "bi-file-earmark-text",
    title: "No se encontraron propuestas",
    description: message
  }));
  context.dom.emptyStateContainer.classList.remove("d-none");
};

const render = (context, propuestas = [], emptyMessage) => {
  if (!context.dom.propuestasContainer || !Array.isArray(propuestas))
    return;
  context.dom.propuestasContainer.replaceChildren();
  updateCount(context, propuestas.length);
  if (propuestas.length === 0) {
    renderEmptyState(context, emptyMessage ?? "No hay propuestas que coincidan con la búsqueda.");
    return;
  }
  context.dom.emptyStateContainer?.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  propuestas.forEach((propuesta) => {
    const element = createPropuestaElement(context, propuesta);
    if (element) {
      fragment.appendChild(element);
    }
  });
  context.dom.propuestasContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createPropuestaElement = (context, propuesta) => {
  if (!context.dom.propuestaTemplate)
    return null;
  const clone = context.dom.propuestaTemplate.content.cloneNode(true);
  const propuestaElement = clone.querySelector(".propuesta-item");
  if (!propuestaElement)
    return null;
  propuestaElement.dataset.propuestaId = propuesta.id;
  setContent(context, clone, ".propuesta-title", propuesta.titulo);
  setContent(context, clone, ".propuesta-id", `ID: ${propuesta.id}`);
  setContent(context, clone, ".propuesta-ciclo", propuesta.cicloAcademico);
  renderParticipantes(context, clone, propuesta.participantes);
  renderPilotoAntecedente(context, clone, propuesta.tieneAntecedentePiloto);
  renderVigencia(context, clone, propuesta.vigente);
  return clone;
};

const updateCount = (context, count) => {
  if (!context.dom.propuestasCount)
    return false;
  context.dom.propuestasCount.textContent = `${count} ${count === 1 ? "propuesta" : "propuestas"}`;
  return true;
};

const handlePropuestasContainerClick = async (context, onEdit, onDelete, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button || !context.dom.propuestasContainer.contains(button))
      return false;
    const propuestaElement = button.closest(".propuesta-item");
    if (!propuestaElement)
      return false;
    const propuestaId = Number(propuestaElement.dataset.propuestaId);
    if (!Number.isInteger(propuestaId) || propuestaId <= 0)
      return false;
    switch (button.dataset.action) {
      case "edit":
        await onEdit?.(propuestaId);
        break;
      case "delete":
        await onDelete?.(propuestaId);
        break;
    }
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context, { onEdit, onDelete } = {}) => {
  if (!context.dom.propuestasContainer)
    return false;
  initPropuestasContainerClickEvent(context, onEdit, onDelete);
  return true;
};

const initPropuestasContainerClickEvent = (context, onEdit, onDelete) => {
  context.dom.propuestasContainer.addEventListener("click", handlePropuestasContainerClick.bind(null, context, onEdit, onDelete));
  return true;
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

export default { init, render, showMessage, initEvent, validateDom };
