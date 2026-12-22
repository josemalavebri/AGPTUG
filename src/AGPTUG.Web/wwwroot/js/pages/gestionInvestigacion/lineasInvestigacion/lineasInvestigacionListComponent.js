import emptyStateUI from "../../../components/ui/emptyState.js";
import sublineasList from "./sublineasInvestigacionListComponent.js";

const tableBody = document.querySelector("#lineasTableBody");
const rowTemplate = document.querySelector("#lineaRowTemplate");
const countElement = document.querySelector("#lineasCount");
const emptyState = document.querySelector("#lineasEmptyState");

const renderEmptyState = () => {
  emptyState.replaceChildren(
    emptyStateUI.createEmptyState({
      icon: "bi-diagram-3",
      title: "No se encontraron líneas",
      description:
        "No hay líneas de investigación que coincidan con la búsqueda.",
    }),
  );
  emptyState.classList.remove("d-none");
};

const renderSublineas = (linea, sublineas) => {
  const host = tableBody.querySelector(
    `.sublineas-host[data-linea-id="${Number(linea.id)}"]`,
  );
  if (host) sublineasList.renderSublineas(host, linea, sublineas);

  const count = tableBody
    .querySelector(`.linea-row[data-linea-id="${Number(linea.id)}"]`)
    ?.querySelector('[data-field="totalSublineas"]');
  if (count) count.textContent = sublineas.length;
};

const renderLineas = (lineas = [], sublineasCache = new Map()) => {
  if (!tableBody || !rowTemplate) return;

  tableBody.replaceChildren();
  countElement.textContent = `${lineas.length} ${
    lineas.length === 1 ? "línea" : "líneas"
  }`;

  if (lineas.length === 0) {
    renderEmptyState();
    return;
  }

  emptyState.classList.add("d-none");
  lineas.forEach((linea) => {
    const fragment = rowTemplate.content.cloneNode(true);
    const lineaRow = fragment.querySelector(".linea-row");
    const sublineasRow = fragment.querySelector(".sublineas-row");
    const host = sublineasRow.querySelector(".sublineas-host");

    lineaRow.dataset.lineaId = linea.id;
    sublineasRow.dataset.lineaId = linea.id;
    lineaRow.querySelector('[data-field="nombre"]').textContent = linea.nombre;
    lineaRow.querySelector('[data-field="id"]').textContent = `ID: ${linea.id}`;
    host.dataset.lineaId = linea.id;

    const cachedSublineas = sublineasCache.get(Number(linea.id));
    const totalSublineas = lineaRow.querySelector(
      '[data-field="totalSublineas"]',
    );
    totalSublineas.textContent =
      cachedSublineas?.length ?? linea.totalSublineas;

    if (cachedSublineas) {
      sublineasList.renderSublineas(host, linea, cachedSublineas);
    }

    tableBody.append(fragment);
  });
};

const initEvents = ({
  onToggleSublineas,
  onEdit,
  onDelete,
  onEditSublinea,
  onDeleteSublinea,
}) => {
  tableBody?.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-action]");
    if (!button || !tableBody.contains(button)) return;

    const lineaRow = button.closest(".linea-row");
    const sublineasRow = button.closest(".sublineas-row");
    const lineaId = Number(
      lineaRow?.dataset.lineaId ?? sublineasRow?.dataset.lineaId,
    );
    if (!lineaId) return;

    switch (button.dataset.action) {
      case "toggle-sublineas": {
        const detailsRow = lineaRow.nextElementSibling;
        const isExpanded = !detailsRow.classList.contains("d-none");
        detailsRow.classList.toggle("d-none", isExpanded);
        button.setAttribute("aria-expanded", String(!isExpanded));
        if (!isExpanded) await onToggleSublineas?.(lineaId);
        break;
      }
      case "edit":
        await onEdit?.(lineaId);
        break;
      case "delete":
        await onDelete?.(lineaId);
        break;
      case "edit-sublinea": {
        const sublineaId = Number(
          button.closest(".sublinea-row")?.dataset.sublineaId,
        );
        if (sublineaId) await onEditSublinea?.(sublineaId);
        break;
      }
      case "delete-sublinea": {
        const sublineaId = Number(
          button.closest(".sublinea-row")?.dataset.sublineaId,
        );
        if (sublineaId) await onDeleteSublinea?.(sublineaId);
        break;
      }
    }
  });
};

export default {
  renderLineas,
  renderSublineas,
  initEvents,
};
