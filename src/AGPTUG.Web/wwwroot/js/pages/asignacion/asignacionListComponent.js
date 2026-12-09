export function createAsignacionListComponent({ onAssign }) {
  const tableBody = document.querySelector("#proposalTable");
  const searchInput = document.querySelector("#searchInput");
  const countElement = document.querySelector("#recordCount");
  const proposalCount = document.querySelector("#proposalCount");
  const emptyState = document.querySelector("#proposalEmptyState");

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
      (asignacion) => Number(asignacion.propuestaId) === Number(propuestaId),
    );
  }

  function getEstudiantes(propuesta) {
    return (propuesta.participantes ?? [])
      .map((estudiante) =>
        `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim(),
      )
      .filter(Boolean);
  }

  function createCell(content, className = "") {
    const cell = document.createElement("td");

    cell.textContent = content ?? "";

    if (className) {
      cell.className = className;
    }

    return cell;
  }

  // ESTADO DE ASIGNACIÓN
  // 1 = Pendiente
  // 2 = Asignado
  // 3 = Cambio sugerido
  function createAssignmentBadge(asignacion) {
    const badge = document.createElement("span");

    if (!asignacion) {
      badge.className = "badge bg-secondary-subtle text-secondary";
      badge.textContent = "Sin asignar";
      return badge;
    }

    badge.className = "badge";

    switch (Number(asignacion.estadoAsignacionId)) {
      case 1:
        badge.classList.add("bg-secondary-subtle", "text-secondary");
        badge.textContent = "Pendiente";
        break;

      case 2:
        badge.classList.add("bg-success-subtle", "text-success");
        badge.textContent = "Asignado";
        break;

      case 3:
        badge.classList.add("bg-warning-subtle", "text-warning-emphasis");
        badge.textContent = "Cambio sugerido";
        break;

      default:
        badge.classList.add("bg-secondary-subtle", "text-secondary");
        badge.textContent = asignacion.estadoAsignacion || "Desconocido";
    }

    return badge;
  }

  // ESTADO DE REVISIÓN
  function createRevisionBadge(asignacion) {
    if (!asignacion) {
      const text = document.createElement("span");

      text.className = "text-muted";
      text.textContent = "—";

      return text;
    }

    const badge = document.createElement("span");
    const estado = asignacion.estadoRevision || "Sin estado";
    const normalized = estado.toLowerCase();

    badge.className = "badge";

    if (normalized.includes("aprob")) {
      badge.classList.add("bg-success-subtle", "text-success");
    } else if (normalized.includes("rechaz")) {
      badge.classList.add("bg-danger-subtle", "text-danger");
    } else if (
      normalized.includes("observ") ||
      normalized.includes("pendient") ||
      normalized.includes("cambio")
    ) {
      badge.classList.add("bg-warning-subtle", "text-warning-emphasis");
    } else {
      badge.classList.add("bg-secondary-subtle", "text-secondary");
    }

    badge.textContent = estado;

    return badge;
  }

  // BOTÓN DE ACCIÓN
  function createActionButton(propuesta, asignacion) {
    const button = document.createElement("button");

    button.type = "button";
    button.className = "btn btn-sm";

    const estadoId = Number(asignacion?.estadoAsignacionId);

    // SIN ASIGNACIÓN O PENDIENTE
    if (!asignacion || estadoId === 1) {
      button.classList.add("btn-primary");

      button.innerHTML = '<i class="bi bi-person-plus me-1"></i> Asignar';

      button.addEventListener("click", () => {
        onAssign(propuesta);
      });

      return button;
    }

    // CAMBIO SUGERIDO
    // Permite seleccionar un nuevo revisor.
    if (estadoId === 3) {
      button.classList.add("btn-outline-warning");

      button.innerHTML =
        '<i class="bi bi-arrow-repeat me-1"></i> Cambiar revisor';

      button.addEventListener("click", () => {
        onAssign(propuesta);
      });

      return button;
    }

    // ASIGNADO
    if (estadoId === 2) {
      button.classList.add("btn-outline-success");
      button.disabled = true;

      button.innerHTML = '<i class="bi bi-check-circle me-1"></i> Asignado';

      return button;
    }

    // OTROS ESTADOS
    button.classList.add("btn-outline-secondary");
    button.disabled = true;
    button.textContent = "No disponible";

    return button;
  }

  // FILA DE PROPUESTA
  function renderRow(propuesta) {
    const asignacion = getAsignacion(propuesta.id);
    const row = document.createElement("tr");

    // PROPUESTA
    const titleCell = createCell(
      propuesta.titulo || "Sin título",
      "ps-4 fw-semibold",
    );

    // ESTUDIANTES
    const estudiantes = getEstudiantes(propuesta);

    const studentsCell = createCell(
      estudiantes.join(" / ") || "Sin estudiantes",
    );

    // FECHA DE REGISTRO
    const dateCell = createCell(formatDate(propuesta.fechaRegistro));

    // DOCENTE REVISOR
    const reviewerCell = createCell(
      asignacion?.revisor || "Sin asignar",
      asignacion ? "fw-medium" : "text-muted",
    );

    // ESTADO DE ASIGNACIÓN
    const assignmentCell = document.createElement("td");
    assignmentCell.append(createAssignmentBadge(asignacion));

    // ESTADO DE REVISIÓN
    const revisionCell = document.createElement("td");
    revisionCell.append(createRevisionBadge(asignacion));

    // ACCIÓN
    const actionCell = document.createElement("td");
    actionCell.className = "text-center pe-4";
    actionCell.append(createActionButton(propuesta, asignacion));

    row.append(
      titleCell,
      studentsCell,
      dateCell,
      reviewerCell,
      assignmentCell,
      revisionCell,
      actionCell,
    );

    return row;
  }

  // RENDERIZAR TABLA
  function render() {
    const search = searchInput?.value.trim().toLowerCase() || "";

    const filteredPropuestas = propuestas.filter((propuesta) => {
      const asignacion = getAsignacion(propuesta.id);
      const estudiantes = getEstudiantes(propuesta).join(" ");

      const contenido = [
        propuesta.titulo,
        estudiantes,
        asignacion?.revisor,
        asignacion?.estadoAsignacion,
        asignacion?.estadoRevision,
      ]
        .filter(Boolean)
        .join(" ")
        .toLowerCase();

      return contenido.includes(search);
    });

    tableBody.replaceChildren();

    filteredPropuestas.forEach((propuesta) => {
      tableBody.append(renderRow(propuesta));
    });

    // ESTADO VACÍO
    emptyState?.classList.toggle("d-none", filteredPropuestas.length > 0);

    // CONTADORES
    if (proposalCount) {
      proposalCount.textContent = filteredPropuestas.length;
    }

    if (countElement) {
      countElement.textContent = `Mostrando ${filteredPropuestas.length} de ${propuestas.length} propuestas`;
    }
  }

  // ACTUALIZAR DATOS
  function setData(nuevasPropuestas = [], nuevasAsignaciones = []) {
    propuestas = Array.isArray(nuevasPropuestas) ? nuevasPropuestas : [];

    asignaciones = Array.isArray(nuevasAsignaciones) ? nuevasAsignaciones : [];

    render();
  }

  searchInput?.addEventListener("input", render);

  return {
    setData,
    render,
  };
}
