
import debounce from "../../utils/debounce.js";

const searchInput = document.querySelector("#searchInput");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const getSearchTerm = () =>
  searchInput?.value.trim().toLowerCase() ?? "";

const filterRoles = (roles = []) => {
  const search = getSearchTerm();

if (!search) return roles;

return roles.filter((rol) =>
  rol.nombre?.toLowerCase().includes(search)
);
};

const reset = (onFilter) =>
{
    if (searchInput) searchInput.value = "";
    onFilter();
};

const initEvents = (onFilter) =>
{
    const debouncedFilter = debounce(onFilter, 300);

    searchInput?.addEventListener("input", debouncedFilter);

    resetFiltersButton?.addEventListener("click", () =>
      reset(onFilter)
    );
};

export default { filterRoles, initEvents };
