import emptyStateUI from "../../../components/ui/emptyState.js";

const cicloContainer = document.querySelector("#cicloContainer");
const cicloTemplate = document.querySelector("#cicloTemplate");
const emptyStateContainer = document.querySelector("#emptyState");

const setContent = (container, selector, value) => {
  const element = container.querySelector(selector);

  if (element) {
    element.textContent = value ?? "";
  }
};

const formatDate = (value) => {
  if (!value) return "—";

  const [year, month, day] = value.split("-");

  if (!year || !month || !day) return value;

  return `${day}/${month}/${year}`;
};

const getEstadoClass = (estado) => {
  const normalized = estado?.trim().toLowerCase();

  const classes = {
    vigente: "text-bg-success",
    cerrado: "text-bg-secondary",
    planificado: "text-bg-info",
  };

  return classes[normalized] ?? "text-bg-light";
};

const createCicloElement = (ciclo) => {
  if (!cicloTemplate) return null;

  const clone = cicloTemplate.content.cloneNode(true);
  const cicloElement = clone.querySelector(".ciclo-item");

  if (cicloElement) {
    cicloElement.dataset.cicloId = ciclo.id;
  }

  setContent(clone, ".ciclo-name", ciclo.nombre);
  setContent(clone, ".ciclo-id", `ID: ${ciclo.id}`);
  setContent(clone, ".ciclo-fecha-inicio", formatDate(ciclo.fechaInicio));
  setContent(clone, ".ciclo-fecha-fin", formatDate(ciclo.fechaFin));

  const estadoElement = clone.querySelector(".ciclo-estado");

  if (estadoElement) {
    estadoElement.textContent = ciclo.estadoCiclo ?? "Sin estado";
    estadoElement.classList.add(getEstadoClass(ciclo.estadoCiclo));
  }

  return clone;
};

const renderEmptyState = () => {
  if (!emptyStateContainer) return;

  emptyStateContainer.replaceChildren(
    emptyStateUI.createEmptyState({
      icon: "bi-calendar-range",
      title: "No se encontraron ciclos",
      description: "No hay ciclos académicos que coincidan con la búsqueda.",
    }),
  );

  emptyStateContainer.classList.remove("d-none");
};

const renderCiclos = (ciclos = []) => {
  if (!cicloContainer || !Array.isArray(ciclos)) return;

  cicloContainer.replaceChildren();

  if (ciclos.length === 0) {
    renderEmptyState();
    return;
  }

  emptyStateContainer?.classList.add("d-none");

  const fragment = document.createDocumentFragment();

  ciclos.forEach((ciclo) => {
    const element = createCicloElement(ciclo);

    if (element) {
      fragment.appendChild(element);
    }
  });

  cicloContainer.appendChild(fragment);
};

const initEvents = ({ onEdit, onDelete }) => {
  cicloContainer?.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action]");

    if (!button || !cicloContainer.contains(button)) return;

    const cicloElement = button.closest(".ciclo-item");
    const cicloId = Number(cicloElement?.dataset.cicloId);

    if (!cicloId) return;

    switch (button.dataset.action) {
      case "edit":
        onEdit?.(cicloId);
        break;

      case "delete":
        onDelete?.(cicloId);
        break;
    }
  });
};

export default {
  renderCiclos,
  initEvents,
};
