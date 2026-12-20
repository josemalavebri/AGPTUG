import pilotoService from "../../../services/gestionAcademica/pilotos/pilotoService.js";

export function createPilotoSelectorModalComponent({ onSelect }) {
  const modalElement = document.querySelector("#pilotoSelectorModal");

  if (!modalElement) {
    console.error("No se encontró #pilotoSelectorModal.");
    return null;
  }

  const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

  const searchInput = modalElement.querySelector("#buscarPiloto");
  const clearButton = modalElement.querySelector("#limpiarBusquedaPiloto");

  const initialState = modalElement.querySelector("#pilotoSearchInitial");
  const loadingState = modalElement.querySelector("#pilotoSearchLoading");
  const resultsContainer = modalElement.querySelector("#pilotoSearchResults");
  const emptyState = modalElement.querySelector("#pilotoSearchEmpty");
  const errorState = modalElement.querySelector("#pilotoSearchError");

  const pilotoAnterior = document.querySelector("#pilotoAnterior");

  let debounceTimer = null;
  let requestId = 0;

  function showState(state) {
    initialState.classList.toggle("d-none", state !== "initial");
    loadingState.classList.toggle("d-none", state !== "loading");
    resultsContainer.classList.toggle("d-none", state !== "results");
    emptyState.classList.toggle("d-none", state !== "empty");
    errorState.classList.toggle("d-none", state !== "error");
  }

  function clearResults() {
    resultsContainer.replaceChildren();
  }

  function reset() {
    clearTimeout(debounceTimer);
    requestId++;

    searchInput.value = "";

    clearResults();
    showState("initial");
  }

  function open() {
    reset();
    modal.show();
  }

  function createResult(piloto) {
    const button = document.createElement("button");

    button.type = "button";
    button.className = "list-group-item list-group-item-action";

    const title = document.createElement("div");
    title.className = "fw-semibold";
    title.textContent = piloto.titulo;

    const details = document.createElement("small");
    details.className = "text-muted";

    details.textContent = `${piloto.cicloInicio} · ${piloto.estadoVigencia}`;

    button.append(title, details);

    button.addEventListener("click", () => {
      onSelect?.(piloto);
      modal.hide();
    });

    return button;
  }

  async function search(term) {
    const currentRequestId = ++requestId;

    showState("loading");
    clearResults();

    try {
      const response = await pilotoService.getAll({
        buscar: term,
      });

      if (currentRequestId !== requestId) return;

      const pilotos = Array.isArray(response)
        ? response
        : (response?.data ?? []);

      const availablePilotos = pilotos.filter(
        (piloto) =>
          piloto.activo === true && piloto.estadoVigencia !== "Vencido",
      );

      if (availablePilotos.length === 0) {
        showState("empty");
        return;
      }

      availablePilotos.forEach((piloto) => {
        resultsContainer.appendChild(createResult(piloto));
      });

      showState("results");
    } catch (error) {
      if (currentRequestId !== requestId) return;

      console.error("Error al buscar pilotos:", error);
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

  searchInput.addEventListener("input", handleSearch);
  clearButton.addEventListener("click", handleClear);

  modalElement.addEventListener("shown.bs.modal", () => {
    searchInput.focus();
  });

  modalElement.addEventListener("hidden.bs.modal", reset);

  document
    .querySelector("#buscarPilotoButton")
    ?.addEventListener("click", open);

  return {
    open,
    reset,
  };
}
