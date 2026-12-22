const searchInput = document.querySelector("#areaSearchInput");
const resetFiltersButton = document.querySelector("#resetAreasFiltersButton");

const filterAreas = (areas = []) => {
  const search = searchInput?.value.trim().toLocaleLowerCase() ?? "";

  return areas.filter((area) =>
    area.nombre.toLocaleLowerCase().includes(search),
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
  filterAreas,
  initEvents,
};
