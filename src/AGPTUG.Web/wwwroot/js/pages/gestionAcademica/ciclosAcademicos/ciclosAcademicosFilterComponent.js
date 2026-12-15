const searchInput = document.querySelector("#searchInput");
const estadoFilter = document.querySelector("#estadoFilter");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const renderEstados = (estados = []) => {
  if (!estadoFilter) return;

  estadoFilter.replaceChildren();

  const defaultOption = document.createElement("option");

  defaultOption.value = "";
  defaultOption.textContent = "Todos los estados";

  estadoFilter.appendChild(defaultOption);

  estados.forEach((estado) => {
    const option = document.createElement("option");

    option.value = estado.id;
    option.textContent = estado.nombre;

    estadoFilter.appendChild(option);
  });
};

const filterCiclos = (ciclos = []) => {
  const search = searchInput?.value.trim().toLowerCase() ?? "";
  const estado = estadoFilter?.selectedOptions[0]?.textContent ?? "";
  const estadoId = estadoFilter?.value ?? "";

  return ciclos.filter((ciclo) => {
    const matchesName = ciclo.nombre?.toLowerCase().includes(search);
    const matchesEstado = !estadoId || ciclo.estadoCiclo === estado;

    return matchesName && matchesEstado;
  });
};

const reset = () => {
  if (searchInput) searchInput.value = "";
  if (estadoFilter) estadoFilter.value = "";
};

const initEvents = (onFilter) => {
  searchInput?.addEventListener("input", onFilter);
  estadoFilter?.addEventListener("change", onFilter);

  resetFiltersButton?.addEventListener("click", () => {
    reset();
    onFilter?.();
  });
};

export default {
  renderEstados,
  filterCiclos,
  initEvents,
};
