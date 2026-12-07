const searchInput = document.querySelector("#searchInput");
const vigenciaFilter = document.querySelector("#vigenciaFilter");
const activoFilter = document.querySelector("#activoFilter");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const filterPilotos = (pilotos = []) => {
  const search = searchInput?.value.trim().toLowerCase() ?? "";
  const vigencia = vigenciaFilter?.value ?? "";
  const activo = activoFilter?.value ?? "";

  return pilotos.filter((piloto) => {
    const matchesSearch =
      piloto.titulo?.toLowerCase().includes(search) ||
      piloto.cicloInicio?.toLowerCase().includes(search);

    const matchesVigencia = !vigencia || piloto.estadoVigencia === vigencia;

    const matchesActivo = !activo || String(piloto.activo) === activo;

    return matchesSearch && matchesVigencia && matchesActivo;
  });
};

const reset = () => {
  if (searchInput) searchInput.value = "";
  if (vigenciaFilter) vigenciaFilter.value = "";
  if (activoFilter) activoFilter.value = "";
};

const initEvents = (onFilter) => {
  searchInput?.addEventListener("input", onFilter);
  vigenciaFilter?.addEventListener("change", onFilter);
  activoFilter?.addEventListener("change", onFilter);

  resetFiltersButton?.addEventListener("click", () => {
    reset();
    onFilter?.();
  });
};

export default {
  filterPilotos,
  initEvents,
};
