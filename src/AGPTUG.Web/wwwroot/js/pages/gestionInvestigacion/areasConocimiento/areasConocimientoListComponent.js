import emptyStateUI from "../../../components/ui/emptyState.js";

const tableBody = document.querySelector("#areasTableBody");
const rowTemplate = document.querySelector("#areaRowTemplate");
const countElement = document.querySelector("#areasCount");
const emptyState = document.querySelector("#areasEmptyState");

const renderAreas = (areas = []) => {
  if (!tableBody || !rowTemplate) return;

  tableBody.replaceChildren();
  countElement.textContent = `${areas.length} ${
    areas.length === 1 ? "área" : "áreas"
  }`;

  if (areas.length === 0) {
    emptyState.replaceChildren(
      emptyStateUI.createEmptyState({
        icon: "bi-lightbulb",
        title: "No se encontraron áreas",
        description:
          "No hay áreas de conocimiento que coincidan con la búsqueda.",
      }),
    );
    emptyState.classList.remove("d-none");
    return;
  }

  emptyState.classList.add("d-none");
  areas.forEach((area) => {
    const row = rowTemplate.content.firstElementChild.cloneNode(true);
    row.dataset.areaId = area.id;
    row.querySelector('[data-field="nombre"]').textContent = area.nombre;
    row.querySelector('[data-field="id"]').textContent = `ID: ${area.id}`;
    tableBody.appendChild(row);
  });
};

const initEvents = ({ onEdit, onDelete }) => {
  tableBody?.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-action]");
    if (!button || !tableBody.contains(button)) return;

    const id = Number(button.closest(".area-row")?.dataset.areaId);
    if (!id) return;

    if (button.dataset.action === "edit") {
      await onEdit?.(id);
    } else if (button.dataset.action === "delete") {
      await onDelete?.(id);
    }
  });
};

export default {
  renderAreas,
  initEvents,
};
