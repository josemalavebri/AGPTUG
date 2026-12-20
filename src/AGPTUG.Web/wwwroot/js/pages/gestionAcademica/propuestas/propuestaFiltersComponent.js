export function createPropuestaFiltersComponent({ onChange } = {}) {
  const searchInput = document.querySelector("#searchInput");
  const vigenciaFilter = document.querySelector("#vigenciaFilter");
  const resetFiltersButton = document.querySelector("#resetFiltersButton");

  if (!searchInput || !vigenciaFilter || !resetFiltersButton) {
    console.error("No se encontraron los elementos de filtros de propuestas.");
    return null;
  }

  function getFilters() {
    return {
      buscar: searchInput.value.trim().toLowerCase(),
      vigente: vigenciaFilter.value,
    };
  }

  function notifyChanges() {
    onChange?.(getFilters());
  }

  function clearFilters() {
    searchInput.value = "";
    vigenciaFilter.value = "";

    notifyChanges();
  }

  searchInput.addEventListener("input", notifyChanges);
  vigenciaFilter.addEventListener("change", notifyChanges);
  resetFiltersButton.addEventListener("click", clearFilters);

  return {
    getFilters,
    clearFilters,
  };
}
