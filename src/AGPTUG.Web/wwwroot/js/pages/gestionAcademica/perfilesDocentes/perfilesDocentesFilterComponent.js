import debounce from "../../../utils/debounce.js";

const searchInput = document.querySelector("#searchInput");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const getSearchTerm = () => searchInput?.value.trim().toLowerCase() ?? "";

const filterPerfilesDocentes = (perfiles = []) => {
  const search = getSearchTerm();

  if (!search) return perfiles;

  return perfiles.filter((perfil) => {
    const nombres = perfil.nombres?.toLowerCase() ?? "";
    const apellidos = perfil.apellidos?.toLowerCase() ?? "";
    const cedula = perfil.cedula?.toLowerCase() ?? "";
    const titulo = perfil.tituloAcademico?.toLowerCase() ?? "";
    const especialidad = perfil.especialidad?.toLowerCase() ?? "";
    const tipoTrabajo = perfil.tipoTrabajoTitulacion?.toLowerCase() ?? "";

    return (
      nombres.includes(search) ||
      apellidos.includes(search) ||
      `${nombres} ${apellidos}`.includes(search) ||
      cedula.includes(search) ||
      titulo.includes(search) ||
      especialidad.includes(search) ||
      tipoTrabajo.includes(search)
    );
  });
};

const reset = (onFilter) => {
  if (searchInput) {
    searchInput.value = "";
  }

  onFilter?.();
};

const initEvents = (onFilter) => {
  const debouncedFilter = debounce(onFilter, 300);

  searchInput?.addEventListener("input", debouncedFilter);

  resetFiltersButton?.addEventListener("click", () => {
    reset(onFilter);
  });
};

export default {
  filterPerfilesDocentes,
  initEvents,
};
