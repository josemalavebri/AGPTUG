// Archivo: usuarioFilterComponent.js

import debounce from "../../../utils/debounce.js";

const searchInput = document.querySelector("#searchInput");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const getSearchTerm = () => searchInput?.value.trim().toLowerCase() ?? "";

const filterUsers = (users = []) => {
  const search = getSearchTerm();

  if (!search) return users;

  return users.filter((user) => {
    const nombres = user.nombres?.toLowerCase() ?? "";
    const apellidos = user.apellidos?.toLowerCase() ?? "";
    const cedula = user.cedula?.toLowerCase() ?? "";
    const correo = user.correo?.toLowerCase() ?? "";

    const roles =
      user.roles
        ?.filter((role) => role.activo)
        .map((role) => role.nombre?.toLowerCase() ?? "")
        .join(" ") ?? "";

    return (
      nombres.includes(search) ||
      apellidos.includes(search) ||
      `${nombres} ${apellidos}`.includes(search) ||
      cedula.includes(search) ||
      correo.includes(search) ||
      roles.includes(search)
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
