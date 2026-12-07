const pilotoContainer = document.querySelector("#pilotoContainer");
const pilotoTemplate = document.querySelector("#pilotoTemplate");
const emptyStateContainer = document.querySelector("#emptyState");
const pilotosCount = document.querySelector("#pilotosCount");

const formatDate = (value) => {
  if (!value) return "—";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  }).format(date);
};

const setText = (container, selector, value) => {
  const element = container.querySelector(selector);

  if (element) element.textContent = value ?? "—";
};

const configureBadge = (element, value, classes) => {
  if (!element) return;

  element.classList.remove(
    "text-bg-success",
    "text-bg-warning",
    "text-bg-danger",
    "text-bg-secondary",
  );

  element.textContent = value;

  element.classList.add(classes[value] ?? "text-bg-secondary");
};

const createPilotoElement = (piloto) => {
  if (!pilotoTemplate) return null;

  const clone = pilotoTemplate.content.cloneNode(true);
  const row = clone.querySelector(".piloto-item");

  row.dataset.pilotoId = piloto.id;

  setText(clone, ".piloto-title", piloto.titulo);
  setText(
    clone,
    ".piloto-version",
    `Versión aprobada #${piloto.versionAprobadaId}`,
  );
  setText(clone, ".piloto-ciclo", piloto.cicloInicio);
  setText(clone, ".piloto-fecha", formatDate(piloto.fechaCreacion));

  configureBadge(
    clone.querySelector(".piloto-vigencia"),
    piloto.estadoVigencia,
    {
      Vigente: "text-bg-success",
      "Por vencer": "text-bg-warning",
      Vencido: "text-bg-danger",
    },
  );

  const activoElement = clone.querySelector(".piloto-activo");

  configureBadge(activoElement, piloto.activo ? "Activo" : "Inactivo", {
    Activo: "text-bg-success",
    Inactivo: "text-bg-secondary",
  });

  return clone;
};

const renderEmptyState = () => {
  if (!emptyStateContainer) return;

  emptyStateContainer.innerHTML = `
    <i class="bi bi-diagram-3 text-muted fs-1"></i>
    <p class="text-muted mt-3 mb-0">
      No se encontraron pilotos que coincidan con los filtros.
    </p>
  `;

  emptyStateContainer.classList.remove("d-none");
};

const renderPilotos = (pilotos = []) => {
  if (!pilotoContainer || !Array.isArray(pilotos)) return;

  pilotoContainer.replaceChildren();

  if (pilotosCount) {
    pilotosCount.textContent = `${pilotos.length} ${pilotos.length === 1 ? "piloto" : "pilotos"}`;
  }

  if (!pilotos.length) {
    renderEmptyState();
    return;
  }

  emptyStateContainer?.classList.add("d-none");

  const fragment = document.createDocumentFragment();

  pilotos.forEach((piloto) => {
    const element = createPilotoElement(piloto);

    if (element) fragment.appendChild(element);
  });

  pilotoContainer.appendChild(fragment);
};

const initEvents = ({ onDetail }) => {
  pilotoContainer?.addEventListener("click", (event) => {
    const button = event.target.closest('[data-action="detail"]');

    if (!button || !pilotoContainer.contains(button)) return;

    const row = button.closest(".piloto-item");
    const id = Number(row?.dataset.pilotoId);

    if (id > 0) onDetail?.(id);
  });
};

export default {
  renderPilotos,
  initEvents,
};
