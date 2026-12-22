const searchInput = document.querySelector("#lineaSearchInput");
const resetFiltersButton = document.querySelector("#resetLineasFiltersButton");

const filterLineas = (lineas = []) => {
  const search = searchInput?.value.trim().toLocaleLowerCase() ?? "";
  if (!search) return lineas;

  return lineas.filter((linea) =>
    linea.nombre.toLocaleLowerCase().includes(search),
  );
};

const reset = () => {
  if (searchInput) searchInput.value = "";
};

const initEvents = (onFilter) => {
  searchInput?.addEventListener("input", onFilter);
  resetFiltersButton?.addEventListener("click", () => {
    reset();
    onFilter?.();
  });
};

export default {
  filterLineas,
  initEvents,
};
