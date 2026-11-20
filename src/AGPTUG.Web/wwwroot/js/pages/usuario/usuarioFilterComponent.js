import debounce from "../../utils/debounce.js";

const searchInput = document.querySelector("#searchInput");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const getSearchTerm = () => searchInput?.value.trim().toLowerCase() ?? "";

const filterUsers = (users = []) => {
  const search = getSearchTerm();

  if (!search) return users;

  return users.filter((user) => {
    const name = user.nombre?.toLowerCase() ?? "";
    const email = user.correo?.toLowerCase() ?? "";

    const roles =
      user.roles?.map((role) => role.nombre?.toLowerCase() ?? "").join(" ") ??
      "";

    return (
      name.includes(search) || email.includes(search) || roles.includes(search)
    );
  });
};

const reset = (onFilter) => {
  if (searchInput) {
    searchInput.value = "";
  }

  onFilter();
};

const initEvents = (onFilter) => {
  const debouncedFilter = debounce(onFilter, 300);

  searchInput?.addEventListener("input", debouncedFilter);

  resetFiltersButton?.addEventListener("click", () => {
    reset(onFilter);
  });
};

export default {
  filterUsers,
  initEvents,
};
