const searchInput = document.querySelector("#searchInput");
const estadoFilter = document.querySelector("#estadoFilter");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const filterRevisions = (revisiones) => {
  const search = searchInput?.value.trim().toLowerCase() ?? "";
  const estado = estadoFilter?.value ?? "";

  return revisiones.filter((revision) => {
    const titulo = (revision.titulo ?? "").toLowerCase();

    const estudiantes = (revision.estudiantes ?? [])
      .map(
        (estudiante) =>
          `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`,
      )
      .join(" ")
      .toLowerCase();

    const matchesSearch =
      titulo.includes(search) || estudiantes.includes(search);

    const matchesEstado =
      !estado ||
      revision.estadoRevision === estado ||
      revision.estadoAsignacion === estado;

    return matchesSearch && matchesEstado;
  });
};

const initEvents = (onFilter) => {
  searchInput?.addEventListener("input", onFilter);
  estadoFilter?.addEventListener("change", onFilter);

  resetFiltersButton?.addEventListener("click", () => {
    if (searchInput) searchInput.value = "";
    if (estadoFilter) estadoFilter.value = "";

    onFilter();
  });
};

export default {
  filterRevisions,
  initEvents,
};
