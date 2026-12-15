export function createEstudianteFilterComponent(onFilter) {
  const searchInput = document.querySelector("#estudianteSearch");

  function normalize(value) {
    return String(value ?? "")
      .normalize("NFD")
      .replace(/[\u0300-\u036f]/g, "")
      .toLowerCase()
      .trim();
  }

  function filter(estudiantes, search) {
    const term = normalize(search);

    if (!term) return estudiantes;

    return estudiantes.filter((estudiante) => {
      const searchableText = normalize(
        [
          estudiante.cedula,
          estudiante.nombres,
          estudiante.apellidos,
          estudiante.correo,
          estudiante.telefono,
        ].join(" "),
      );

      return searchableText.includes(term);
    });
  }

  function bindEvents(estudiantesProvider) {
    searchInput.addEventListener("input", () => {
      const estudiantes = estudiantesProvider();
      const filtered = filter(estudiantes, searchInput.value);

      onFilter(filtered);
    });
  }

  function reset() {
    searchInput.value = "";
  }

  return {
    bindEvents,
    reset,
    filter,
  };
}
