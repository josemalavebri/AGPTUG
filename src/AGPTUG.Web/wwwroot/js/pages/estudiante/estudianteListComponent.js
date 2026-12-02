export function createEstudianteListComponent() {
  const tableBody = document.querySelector("#estudianteTableBody");
  const rowTemplate = document.querySelector("#estudianteRowTemplate");
  const countElement = document.querySelector("#estudianteCount");
  const emptyState = document.querySelector("#estudianteEmptyState");

  if (!tableBody || !rowTemplate || !countElement || !emptyState) {
    throw new Error(
      "No se encontraron todos los elementos necesarios para el listado de estudiantes.",
    );
  }

  function render(estudiantes = []) {
    tableBody.replaceChildren();

    setCount(estudiantes.length);

    if (estudiantes.length === 0) {
      emptyState.classList.remove("d-none");
      emptyState.textContent = "No se encontraron estudiantes.";
      return;
    }

    emptyState.classList.add("d-none");

    const fragment = document.createDocumentFragment();

    estudiantes.forEach((estudiante) => {
      const row = rowTemplate.content.cloneNode(true);
      const element = row.querySelector("tr");

      element.dataset.id = estudiante.id;

      element.querySelector('[data-field="nombre"]').textContent =
        `${estudiante.nombres} ${estudiante.apellidos}`;

      element.querySelector('[data-field="cedula"]').textContent =
        estudiante.cedula ?? "";

      element.querySelector('[data-field="correo"]').textContent =
        estudiante.correo ?? "";

      element.querySelector('[data-field="telefono"]').textContent =
        estudiante.telefono ?? "";

      const statusElement = element.querySelector('[data-field="estado"]');

      statusElement.textContent = estudiante.activo ? "Activo" : "Inactivo";

      statusElement.classList.add(
        ...(estudiante.activo
          ? ["bg-success-subtle", "text-success"]
          : ["bg-secondary-subtle", "text-secondary"]),
      );

      fragment.appendChild(row);
    });

    tableBody.appendChild(fragment);
  }

  function setCount(count) {
    countElement.textContent = count;
  }

  function bindEvents(onEdit, onDelete) {
    tableBody.addEventListener("click", (event) => {
      const button = event.target.closest("[data-action]");

      if (!button) return;

      const row = button.closest("tr");
      const id = Number(row?.dataset.id);

      if (!id) return;

      const action = button.dataset.action;

      if (action === "edit") onEdit(id);
      if (action === "delete") onDelete(id);
    });
  }

  function renderLoading() {
    tableBody.innerHTML = `
      <tr>
        <td colspan="6" class="text-center text-muted py-4">
          Cargando estudiantes...
        </td>
      </tr>
    `;

    emptyState.classList.add("d-none");
    setCount(0);
  }

  return {
    render,
    setCount,
    bindEvents,
    renderLoading,
  };
}
