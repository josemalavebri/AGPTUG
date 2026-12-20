import emptyStateUI from "../../../components/ui/emptyState.js";

export function createPropuestaListComponent() {
  const propuestasContainer = document.querySelector("#propuestasContainer");
  const propuestaTemplate = document.querySelector("#propuestaTemplate");
  const emptyStateContainer = document.querySelector("#propuestasEmptyState");
  const propuestasCount = document.querySelector("#propuestasCount");

  const setContent = (container, selector, value) => {
    const element = container.querySelector(selector);

    if (element) {
      element.textContent = value ?? "";
    }
  };

  const renderParticipantes = (container, participantes = []) => {
    const participantesContainer = container.querySelector(
      ".propuesta-participantes",
    );

    if (!participantesContainer) return;

    participantesContainer.replaceChildren();

    if (!Array.isArray(participantes) || participantes.length === 0) {
      const empty = document.createElement("span");

      empty.className = "text-muted small";
      empty.textContent = "Sin participantes";

      participantesContainer.appendChild(empty);
      return;
    }

    participantes.forEach((participante) => {
      const nombre = document.createElement("div");

      nombre.className = "small";
      nombre.textContent =
        `${participante.nombres ?? ""} ${participante.apellidos ?? ""}`.trim();

      participantesContainer.appendChild(nombre);
    });
  };

  const renderPilotoAntecedente = (container, tieneAntecedentePiloto) => {
    const element = container.querySelector(".propuesta-piloto-antecedente");

    if (!element) return;

    element.className = "propuesta-piloto-antecedente badge";

    if (tieneAntecedentePiloto) {
      element.classList.add("text-bg-info");
      element.textContent = "Con piloto";
    } else {
      element.classList.add("text-bg-light", "border");
      element.textContent = "Sin piloto";
    }
  };

  const renderVigencia = (container, vigente) => {
    const element = container.querySelector(".propuesta-vigencia");

    if (!element) return;

    element.className = "propuesta-vigencia badge";

    if (vigente) {
      element.classList.add("text-bg-success");
      element.textContent = "Vigente";
    } else {
      element.classList.add("text-bg-secondary");
      element.textContent = "No vigente";
    }
  };

  const createPropuestaElement = (propuesta) => {
    if (!propuestaTemplate) return null;

    const clone = propuestaTemplate.content.cloneNode(true);
    const propuestaElement = clone.querySelector(".propuesta-item");

    if (!propuestaElement) return null;

    propuestaElement.dataset.propuestaId = propuesta.id;

    setContent(clone, ".propuesta-title", propuesta.titulo);
    setContent(clone, ".propuesta-id", `ID: ${propuesta.id}`);
    setContent(clone, ".propuesta-ciclo", propuesta.cicloAcademico);

    renderParticipantes(clone, propuesta.participantes);
    renderPilotoAntecedente(clone, propuesta.tieneAntecedentePiloto);
    renderVigencia(clone, propuesta.vigente);

    return clone;
  };

  const renderEmptyState = (message = "No se encontraron propuestas.") => {
    if (!emptyStateContainer) return;

    emptyStateContainer.replaceChildren(
      emptyStateUI.createEmptyState({
        icon: "bi-file-earmark-text",
        title: "No se encontraron propuestas",
        description: message,
      }),
    );

    emptyStateContainer.classList.remove("d-none");
  };

  const updateCount = (count) => {
    if (!propuestasCount) return;

    propuestasCount.textContent = `${count} ${count === 1 ? "propuesta" : "propuestas"}`;
  };

  const render = (propuestas = [], emptyMessage) => {
    if (!propuestasContainer || !Array.isArray(propuestas)) return;

    propuestasContainer.replaceChildren();

    updateCount(propuestas.length);

    if (propuestas.length === 0) {
      renderEmptyState(
        emptyMessage ?? "No hay propuestas que coincidan con la búsqueda.",
      );
      return;
    }

    emptyStateContainer?.classList.add("d-none");

    const fragment = document.createDocumentFragment();

    propuestas.forEach((propuesta) => {
      const element = createPropuestaElement(propuesta);

      if (element) {
        fragment.appendChild(element);
      }
    });

    propuestasContainer.appendChild(fragment);
  };

  const showMessage = (message) => {
    if (!propuestasContainer) return;

    propuestasContainer.replaceChildren();

    updateCount(0);

    if (!emptyStateContainer) return;

    emptyStateContainer.replaceChildren();

    const messageElement = document.createElement("div");

    messageElement.className = "text-center text-muted py-5";
    messageElement.textContent = message;

    emptyStateContainer.appendChild(messageElement);
    emptyStateContainer.classList.remove("d-none");
  };

  const initEvents = ({ onEdit, onDelete } = {}) => {
    if (!propuestasContainer) return;

    propuestasContainer.addEventListener("click", (event) => {
      const button = event.target.closest("[data-action]");

      if (!button || !propuestasContainer.contains(button)) return;

      const propuestaElement = button.closest(".propuesta-item");

      if (!propuestaElement) return;

      const propuestaId = Number(propuestaElement.dataset.propuestaId);

      if (!Number.isInteger(propuestaId) || propuestaId <= 0) return;

      switch (button.dataset.action) {
        case "edit":
          onEdit?.(propuestaId);
          break;

        case "delete":
          onDelete?.(propuestaId);
          break;
      }
    });
  };

  return {
    render,
    showMessage,
    initEvents,
  };
}
