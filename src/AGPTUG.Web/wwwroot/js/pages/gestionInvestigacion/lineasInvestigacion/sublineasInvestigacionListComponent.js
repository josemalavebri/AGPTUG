import emptyStateUI from "../../../components/ui/emptyState.js";

const sectionTemplate = document.querySelector("#sublineasSectionTemplate");
const rowTemplate = document.querySelector("#sublineaRowTemplate");

const renderSublineas = (host, linea, sublineas = []) => {
  if (!host || !sectionTemplate || !rowTemplate) return;

  const section = sectionTemplate.content.firstElementChild.cloneNode(true);
  section.querySelector('[data-field="lineaNombre"]').textContent =
    linea.nombre;
  const tableBody = section.querySelector(".sublineas-table-body");
  const emptyState = section.querySelector(".sublineas-empty-state");

  if (sublineas.length === 0) {
    tableBody.closest("table").classList.add("d-none");
    emptyState.replaceChildren(
      emptyStateUI.createEmptyState({
        icon: "bi-diagram-3",
        title: "Sin sublíneas",
        description: "Agrega la primera sublínea para esta línea.",
      }),
    );
    emptyState.classList.remove("d-none");
  } else {
    emptyState.classList.add("d-none");
    sublineas.forEach((sublinea) => {
      const row = rowTemplate.content.firstElementChild.cloneNode(true);
      row.dataset.sublineaId = sublinea.id;
      row.querySelector('[data-field="nombre"]').textContent = sublinea.nombre;
      row.querySelector('[data-field="descripcion"]').textContent =
        sublinea.descripcion || "—";
      tableBody.appendChild(row);
    });
  }

  host.replaceChildren(section);
};

export default { renderSublineas };
