export function createPropuestaListComponent() {
  const tableBody = document.querySelector("#propuestasTableBody");
  const itemTemplate = document.querySelector("#propuestaItemTemplate");
  const emptyState = document.querySelector("#emptyState");
  const propuestasCount = document.querySelector("#propuestasCount");

  const searchInput = document.querySelector("#searchInput");
  const vigenciaFilter = document.querySelector("#vigenciaFilter");
  const resetFiltersButton = document.querySelector("#resetFiltersButton");

  if (!tableBody || !itemTemplate) {
    console.error("No se encontraron los elementos del listado de propuestas.");
    return null;
  }

  let propuestas = [];

  function formatDate(date) {
    if (!date) return "—";

    const parsedDate = new Date(date);

    if (Number.isNaN(parsedDate.getTime())) return "—";

    return new Intl.DateTimeFormat("es-EC", {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
    }).format(parsedDate);
  }

  function renderParticipantes(participantes = []) {
    if (!participantes.length) return "Sin participantes";

    return participantes
      .map((participante) =>
        `${participante.nombres} ${participante.apellidos}`.trim(),
      )
      .join(", ");
  }

  function createPropuestaRow(propuesta) {
    const row = itemTemplate.content.firstElementChild.cloneNode(true);

    row.querySelector('[data-field="titulo"]').textContent =
      propuesta.titulo || "Sin título";

    row.querySelector('[data-field="version"]').textContent =
      `Versión ${propuesta.numeroVersionActual}`;

    row.querySelector('[data-field="participantes"]').textContent =
      renderParticipantes(propuesta.participantes);

    row.querySelector('[data-field="ciclo"]').textContent =
      propuesta.cicloAcademico || "—";

    row.querySelector('[data-field="fecha"]').textContent = formatDate(
      propuesta.fechaRegistro,
    );

    const piloto = row.querySelector('[data-field="piloto"]');

    piloto.textContent = propuesta.esPiloto ? "Sí" : "No";

    piloto.classList.add(propuesta.esPiloto ? "text-primary" : "text-muted");

    const vigencia = row.querySelector('[data-field="vigencia"]');

    vigencia.textContent = propuesta.vigente ? "Vigente" : "No vigente";

    vigencia.classList.add(
      propuesta.vigente ? "text-bg-success" : "text-bg-secondary",
    );

    row.dataset.vigente = String(propuesta.vigente);

    return row;
  }

  function updateCount() {
    if (!propuestasCount) return;

    propuestasCount.textContent = `${propuestas.length} ${
      propuestas.length === 1 ? "propuesta" : "propuestas"
    }`;
  }

  function showEmptyState(message) {
    if (!emptyState) return;

    emptyState.classList.remove("d-none");

    const description = emptyState.querySelector("p");

    if (description) {
      description.textContent = message;
    }
  }

  function applyFilters() {
    const search = searchInput?.value.trim().toLowerCase() || "";
    const vigencia = vigenciaFilter?.value || "";

    const rows = Array.from(tableBody.querySelectorAll("tr"));
    let visibleRows = 0;

    rows.forEach((row) => {
      const matchesSearch = row.textContent.toLowerCase().includes(search);

      const matchesVigencia = !vigencia || row.dataset.vigente === vigencia;

      const visible = matchesSearch && matchesVigencia;

      row.classList.toggle("d-none", !visible);

      if (visible) visibleRows++;
    });

    if (propuestas.length > 0) {
      if (visibleRows === 0) {
        showEmptyState("No hay propuestas que coincidan con los filtros.");
      } else {
        emptyState?.classList.add("d-none");
      }
    }
  }

  function render(data = []) {
    propuestas = Array.isArray(data) ? data : [];

    tableBody.replaceChildren();
    updateCount();

    if (!propuestas.length) {
      showEmptyState("No hay propuestas registradas.");
      return;
    }

    emptyState?.classList.add("d-none");

    const fragment = document.createDocumentFragment();

    propuestas.forEach((propuesta) => {
      fragment.appendChild(createPropuestaRow(propuesta));
    });

    tableBody.appendChild(fragment);

    applyFilters();
  }

  function showMessage(message) {
    tableBody.replaceChildren();

    const row = document.createElement("tr");
    const cell = document.createElement("td");

    cell.colSpan = 6;
    cell.className = "text-center py-4 text-muted";
    cell.textContent = message;

    row.appendChild(cell);
    tableBody.appendChild(row);

    emptyState?.classList.add("d-none");

    propuestasCount && (propuestasCount.textContent = "— propuestas");
  }

  function clearFilters() {
    if (searchInput) searchInput.value = "";
    if (vigenciaFilter) vigenciaFilter.value = "";

    applyFilters();
  }

  searchInput?.addEventListener("input", applyFilters);
  vigenciaFilter?.addEventListener("change", applyFilters);
  resetFiltersButton?.addEventListener("click", clearFilters);

  return {
    render,
    showMessage,
    clearFilters,
  };
}
