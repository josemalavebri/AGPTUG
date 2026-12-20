import estudianteService from "../../../services/gestionAcademica/estudiantes/estudianteService.js";

export function createEstudianteSelectorModalComponent({ onSelect }) {
  const modalElement = document.querySelector("#estudianteSelectorModal");

  if (!modalElement) {
    console.error("No se encontró #estudianteSelectorModal.");
    return null;
  }

  const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

  const searchInput = modalElement.querySelector("#buscarEstudiante");

  const clearButton = modalElement.querySelector("#limpiarBusquedaEstudiante");

  const loading = modalElement.querySelector("#estudianteSearchLoading");

  const initial = modalElement.querySelector("#estudianteSearchInitial");

  const results = modalElement.querySelector("#estudianteSearchResults");

  const empty = modalElement.querySelector("#estudianteSearchEmpty");

  const error = modalElement.querySelector("#estudianteSearchError");

  let targetSelect = null;
  let debounceTimer = null;
  let requestId = 0;

  function showState(state) {
    loading.classList.toggle("d-none", state !== "loading");
    initial.classList.toggle("d-none", state !== "initial");
    empty.classList.toggle("d-none", state !== "empty");
    error.classList.toggle("d-none", state !== "error");
    results.classList.toggle("d-none", state !== "results");
  }

  function clearResults() {
    results.replaceChildren();
  }

  function reset() {
    clearTimeout(debounceTimer);

    requestId++;

    searchInput.value = "";

    clearResults();

    showState("initial");
  }

  function open(select) {
    targetSelect = select;

    reset();

    modal.show();

    searchInput.focus();
  }

  function createResult(estudiante) {
    const button = document.createElement("button");

    button.type = "button";
    button.className = "list-group-item list-group-item-action";

    const content = document.createElement("div");
    content.className =
      "d-flex justify-content-between align-items-center gap-3";

    const information = document.createElement("div");

    const name = document.createElement("div");
    name.className = "fw-semibold";

    name.textContent =
      `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim();

    const details = document.createElement("div");
    details.className = "small text-muted";

    details.textContent = `${estudiante.cedula ?? ""} · ${estudiante.correo ?? ""}`;

    const icon = document.createElement("i");
    icon.className = "bi bi-plus-circle text-primary fs-5";

    information.append(name, details);
    content.append(information, icon);
    button.appendChild(content);

    button.addEventListener("click", () => {
      if (!targetSelect) return;

      onSelect?.({
        select: targetSelect,
        estudiante,
      });

      modal.hide();
    });

    return button;
  }

  async function search(term) {
    const currentRequestId = ++requestId;

    showState("loading");

    clearResults();

    try {
      const response = await estudianteService.getAll({
        buscar: term,
        activo: true,
      });

      // Evita que una respuesta antigua reemplace
      // los resultados de una búsqueda más reciente.
      if (currentRequestId !== requestId) return;

      const estudiantes = Array.isArray(response)
        ? response
        : (response?.data ?? []);

      if (estudiantes.length === 0) {
        showState("empty");
        return;
      }

      estudiantes.forEach((estudiante) => {
        const button = createResult(estudiante);

        // No permitir seleccionar al estudiante
        // que ya está asignado al otro select.
        const otherSelect =
          targetSelect?.id === "estudiante1"
            ? document.querySelector("#estudiante2")
            : document.querySelector("#estudiante1");

        if (otherSelect?.value && Number(otherSelect.value) === estudiante.id) {
          button.disabled = true;
          button.title = "Este estudiante ya está seleccionado.";
        }

        results.appendChild(button);
      });

      showState("results");
    } catch (exception) {
      if (currentRequestId !== requestId) return;

      console.error("Error buscando estudiantes:", exception);

      showState("error");
    }
  }

  function handleSearch() {
    clearTimeout(debounceTimer);

    const term = searchInput.value.trim();

    requestId++;

    clearResults();

    if (term.length < 2) {
      showState("initial");
      return;
    }

    debounceTimer = setTimeout(() => {
      search(term);
    }, 350);
  }

  function handleClear() {
    reset();
    searchInput.focus();
  }

  function initEvents() {
    searchInput.addEventListener("input", handleSearch);

    clearButton.addEventListener("click", handleClear);

    modalElement.addEventListener("hidden.bs.modal", reset);

    document.querySelectorAll("[data-estudiante-target]").forEach((button) => {
      button.addEventListener("click", () => {
        const targetId = button.dataset.estudianteTarget;

        const select = document.querySelector(`#${targetId}`);

        if (!select) return;

        open(select);
      });
    });
  }

  initEvents();

  return {
    open,
    reset,
  };
}
