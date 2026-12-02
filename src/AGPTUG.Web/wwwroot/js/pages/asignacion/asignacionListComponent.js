export function createAsignacionListComponent({ onAssign }) {
  const tableBody = document.querySelector("#proposalTable");
  const searchInput = document.querySelector("#searchInput");
  const countElement = document.querySelector("#recordCount");

  let propuestas = [];
  let asignaciones = [];

  function formatDate(value) {
    if (!value) return "—";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
      return value;
    }

    return new Intl.DateTimeFormat("es-EC", {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      timeZone: "UTC",
    }).format(date);
  }

  function getAsignacion(propuestaId) {
    return asignaciones.find(
      (asignacion) => asignacion.propuestaId === propuestaId,
    );
  }

  function createCell(content, className = "") {
    const cell = document.createElement("td");

    cell.textContent = content ?? "";

    if (className) {
      cell.className = className;
    }

    return cell;
  }

  function createStatusBadge(asignacion) {
    const badge = document.createElement("span");

    if (!asignacion) {
      badge.className = "badge bg-secondary-subtle text-secondary";

      badge.textContent = "Pendiente";

      return badge;
    }

    badge.className = "badge";

    switch (asignacion.estadoAsignacionId) {
      case 1:
        badge.classList.add("bg-secondary-subtle", "text-secondary");
        break;

      case 2:
        badge.classList.add("bg-success-subtle", "text-success");
        break;

      case 3:
        badge.classList.add("bg-warning-subtle", "text-warning-emphasis");
        break;

      default:
        badge.classList.add("bg-secondary-subtle", "text-secondary");
    }

    badge.textContent = asignacion.estadoAsignacion;

    return badge;
  }

  function createActionButton(propuesta, asignacion) {
    const button = document.createElement("button");

    button.type = "button";
    button.className = "btn btn-sm";

    if (!asignacion || asignacion.estadoAsignacionId === 1) {
      button.classList.add("btn-primary");

      button.innerHTML = '<i class="bi bi-person-plus me-1"></i> Asignar';

      button.addEventListener("click", () => {
        onAssign(propuesta);
      });

      return button;
    }

    if (asignacion.estadoAsignacionId === 3) {
      button.classList.add("btn-outline-warning");
      button.disabled = true;
      button.textContent = "Cambio sugerido";

      return button;
    }

    button.classList.add("btn-outline-secondary");
    button.disabled = true;
    button.textContent = "Asignado";

    return button;
  }

  function renderRow(propuesta) {
    const asignacion = getAsignacion(propuesta.id);

    const row = document.createElement("tr");

    const titleCell = createCell(propuesta.titulo, "fw-semibold");

    const estudiantes = [propuesta.estudiante1, propuesta.estudiante2]
      .filter(Boolean)
      .map((estudiante) => `${estudiante.nombres} ${estudiante.apellidos}`);

    const studentsCell = createCell(estudiantes.join(" / ") || "—");

    const dateCell = createCell(formatDate(propuesta.fechaRegistro));

    const statusCell = document.createElement("td");

    if (asignacion) {
      const reviewer = document.createElement("div");

      reviewer.className = "small fw-medium mb-1";
      reviewer.textContent = asignacion.revisor;

      statusCell.append(reviewer, createStatusBadge(asignacion));

      if (asignacion.estadoRevision) {
        const revisionStatus = document.createElement("div");

        revisionStatus.className = "text-muted small mt-1";

        revisionStatus.textContent = `Revisión: ${asignacion.estadoRevision}`;

        statusCell.append(revisionStatus);
      }
    } else {
      statusCell.append(createStatusBadge(null));
    }

    const actionCell = document.createElement("td");
    actionCell.className = "text-center";

    actionCell.append(createActionButton(propuesta, asignacion));

    row.append(titleCell, studentsCell, dateCell, statusCell, actionCell);

    return row;
  }

  function render() {
    const search = searchInput.value.trim().toLowerCase();

    const filteredPropuestas = propuestas.filter((propuesta) => {
      const estudiantes = [propuesta.estudiante1, propuesta.estudiante2]
        .filter(Boolean)
        .map((estudiante) => `${estudiante.nombres} ${estudiante.apellidos}`)
        .join(" ");

      const contenido = `${propuesta.titulo} ${estudiantes}`.toLowerCase();

      return contenido.includes(search);
    });

    tableBody.replaceChildren();

    if (filteredPropuestas.length === 0) {
      const row = document.createElement("tr");
      const cell = document.createElement("td");

      cell.colSpan = 5;
      cell.className = "text-center text-muted py-4";

      cell.textContent =
        propuestas.length === 0
          ? "No hay propuestas registradas."
          : "No se encontraron propuestas.";

      row.append(cell);
      tableBody.append(row);
    } else {
      filteredPropuestas.forEach((propuesta) => {
        tableBody.append(renderRow(propuesta));
      });
    }

    countElement.textContent = `${filteredPropuestas.length} propuestas`;
  }

  function setData(nuevasPropuestas = [], nuevasAsignaciones = []) {
    propuestas = nuevasPropuestas;
    asignaciones = nuevasAsignaciones;

    render();
  }

  searchInput.addEventListener("input", render);

  return {
    setData,
    render,
  };
}
