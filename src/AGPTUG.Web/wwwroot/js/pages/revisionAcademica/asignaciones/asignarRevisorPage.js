import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
import asignacionService from "../../../services/revisionAcademica/asignacionService.js";
import alertUI from "../../../components/ui/alert.js";

const app = document.querySelector("#app");
const searchParams = new URLSearchParams(window.location.search);
const proposalId = Number(searchParams.get("propuestaId"));

const elements = {
  loading: document.querySelector("#assignmentLoading"),
  content: document.querySelector("#assignmentContent"),
  error: document.querySelector("#assignmentError"),
  errorMessage: document.querySelector("#assignmentErrorMessage"),
  errorBackLink: document.querySelector("#assignmentErrorBack"),
  backLink: document.querySelector("#backToAssignments"),
  search: document.querySelector("#buscarRevisor"),
  workType: document.querySelector("#filtroTipoTrabajoTitulacion"),
  career: document.querySelector("#filtroCarrera"),
  area: document.querySelector("#filtroAreaConocimiento"),
  detailModal: document.querySelector("#reviewerDetailsModal"),
  detailModalTitle: document.querySelector("#reviewerDetailsModalTitle"),
  detailModalSubtitle: document.querySelector("#reviewerDetailsModalSubtitle"),
  detailModalContent: document.querySelector("#reviewerDetailsModalContent"),
  total: document.querySelector("#totalRevisores"),
  tableBody: document.querySelector("#revisoresTableBody"),
  emptyState: document.querySelector("#revisoresEmptyState"),
  missingProfileNotice: document.querySelector("#missingProfileNotice"),
  selectedReviewer: document.querySelector("#revisorSeleccionado"),
  assignButton: document.querySelector("#btnAsignarRevisor"),
};

const CAREER_NAMES = new Map([
  [1, "Sistemas"],
  [2, "Software"],
]);

let propuesta = null;
let revisores = [];
let revisorSeleccionado = null;
let reviewerDetailsModal = null;

const normalize = (value) =>
  String(value ?? "")
    .trim()
    .toLocaleLowerCase();

const normalizeCedula = (value) => String(value ?? "").replace(/\D/g, "");

const getRoleNames = (roles = []) =>
  roles
    .map((role) => (typeof role === "string" ? role : role.nombre))
    .filter(Boolean);

const displayValue = (value) =>
  value === null || value === undefined || value === ""
    ? "No registrado"
    : String(value);

const getVersionActual = (item) =>
  item.versionActual ??
  item.versiones?.find((version) => version.esActual) ??
  {};

const getAreas = (revisor) => revisor.perfilDocente.areasConocimiento ?? [];

const getAreaName = (area) => (typeof area === "string" ? area : area.nombre);

const createTextElement = (tagName, text, className = "") => {
  const element = document.createElement(tagName);
  element.textContent = text;
  if (className) element.className = className;
  return element;
};

const setText = (selector, value) => {
  const element = document.querySelector(selector);
  if (element) element.textContent = displayValue(value);
};

const showError = (message) => {
  elements.loading?.classList.add("d-none");
  elements.content?.classList.add("d-none");
  elements.errorMessage.textContent = message;
  elements.error.classList.remove("d-none");
};

const renderPropuesta = (item) => {
  const version = getVersionActual(item);
  const participantes = (item.participantes ?? [])
    .map((persona) =>
      `${persona.nombres ?? ""} ${persona.apellidos ?? ""}`.trim(),
    )
    .filter(Boolean);

  setText("#tituloPropuesta", version.titulo ?? item.titulo);
  setText(
    "#sublineaInvestigacion",
    version.sublineaInvestigacion ?? version.nombreSublinea,
  );
  setText("#cicloAcademico", item.cicloAcademico);
  setText("#participantesPropuesta", participantes.join(" · "));
  setText("#objetivoGeneral", version.objetivoGeneral);
  setText("#objetivosEspecificos", version.objetivosEspecificos);
  setText("#alcance", version.alcance);
  setText(
    "#docenteAuspicia",
    item.docenteAuspicia ??
      (item.tieneDocenteAuspiciante === false ? "No aplica" : null),
  );
  setText(
    "#proyectoFci",
    item.nombreFci ?? (item.esProyectoFci === false ? "No aplica" : null),
  );
};

const getCareer = (usuario) => {
  const id = usuario.carreraId;
  return id
    ? { id, nombre: CAREER_NAMES.get(Number(id)) ?? `Carrera ${id}` }
    : null;
};

const isReviewer = (usuario) =>
  usuario.activo &&
  (usuario.roles ?? []).some((role) => normalize(role) === "revisor");

const loadAssignmentPageData = async (id) => {
  const [proposal, users, profiles, assignments] = await Promise.all([
    propuestaService.getById(id),
    usuarioService.getAll(),
    perfilDocenteService.getAll(),
    asignacionService.getAll(),
  ]);
  const profilesByCedula = new Map(
    (profiles ?? []).map((profile) => [
      normalizeCedula(profile.cedula),
      profile,
    ]),
  );
  const reviewerUsers = (users ?? []).filter(isReviewer);
  let missingProfiles = 0;

  const reviewers = await Promise.all(
    reviewerUsers.map(async (user) => {
      const profileSummary = profilesByCedula.get(normalizeCedula(user.cedula));

      if (!profileSummary) {
        missingProfiles += 1;
        return null;
      }

      const [userDetails, profileDetails] = await Promise.all([
        usuarioService.getById(user.id),
        perfilDocenteService.getById(profileSummary.id),
      ]);
      const persona = { ...user, ...userDetails };
      const matchingAssignments = (assignments ?? []).filter(
        (assignment) => Number(assignment.usuarioId) === Number(user.id),
      );

      return {
        usuario: persona,
        persona,
        perfilDocente: { ...profileSummary, ...profileDetails },
        carrera: getCareer(persona),
        cargaRevision: {
          total: matchingAssignments.length,
          pendientes: matchingAssignments.filter(
            (assignment) => Number(assignment.estadoAsignacionId) === 1,
          ).length,
          asignadas: matchingAssignments.filter(
            (assignment) => Number(assignment.estadoAsignacionId) === 2,
          ).length,
        },
      };
    }),
  );

  return {
    proposal,
    reviewers: reviewers.filter(Boolean),
    missingProfiles,
  };
};

const populateFilter = (select, values, placeholder) => {
  const uniqueValues = new Map();
  values.forEach(({ id, name }) => {
    if (
      name &&
      id !== null &&
      id !== undefined &&
      !uniqueValues.has(String(id))
    ) {
      uniqueValues.set(String(id), name);
    }
  });

  select.replaceChildren(new Option(placeholder, ""));
  [...uniqueValues.entries()]
    .sort((left, right) => left[1].localeCompare(right[1], "es"))
    .forEach(([id, name]) => select.add(new Option(name, id)));
};

const populateFilters = () => {
  populateFilter(
    elements.workType,
    revisores.map(({ perfilDocente }) => ({
      id:
        perfilDocente.tipoTrabajoTitulacionId ??
        perfilDocente.tipoTrabajoTitulacion,
      name: perfilDocente.tipoTrabajoTitulacion,
    })),
    "Todos los tipos",
  );

  populateFilter(
    elements.career,
    revisores.map(({ carrera }) => ({
      id: carrera?.id,
      name: carrera?.nombre,
    })),
    "Todas las carreras",
  );

  populateFilter(
    elements.area,
    revisores.flatMap((revisor) =>
      getAreas(revisor).map((area) => ({
        id: typeof area === "string" ? area : (area.id ?? area.nombre),
        name: getAreaName(area),
      })),
    ),
    "Todas las áreas",
  );
};

const matchesFilters = (revisor) => {
  const persona = revisor.persona;
  const perfil = revisor.perfilDocente;
  const query = normalize(elements.search.value);
  const searchableText = [
    persona.nombres,
    persona.apellidos,
    persona.cedula,
    persona.correo,
    persona.telefono,
    perfil.tituloTercerNivel,
    perfil.tituloCuartoNivel,
    perfil.tipoTrabajoTitulacion,
    revisor.carrera?.nombre,
    ...getAreas(revisor).map(getAreaName),
  ]
    .filter(Boolean)
    .map(normalize)
    .join(" ");

  const selectedWorkType = elements.workType.value;
  const selectedCareer = elements.career.value;
  const selectedArea = elements.area.value;
  const hasSelectedArea = getAreas(revisor).some(
    (area) =>
      String(typeof area === "string" ? area : (area.id ?? area.nombre)) ===
      selectedArea,
  );

  return (
    (!query || searchableText.includes(query)) &&
    (!selectedWorkType ||
      String(perfil.tipoTrabajoTitulacionId ?? perfil.tipoTrabajoTitulacion) ===
        selectedWorkType) &&
    (!selectedCareer || String(revisor.carrera?.id) === selectedCareer) &&
    (!selectedArea || hasSelectedArea)
  );
};

const createField = (label, value) => {
  const field = document.createElement("div");
  field.className = "col-sm-6 mb-3";
  field.append(
    createTextElement("div", label, "small text-muted"),
    createTextElement("div", displayValue(value), "fw-medium"),
  );
  return field;
};

const getReviewerDetail = (reviewer) => {
  const { persona, perfilDocente, carrera, cargaRevision } = reviewer;
  const content = document.createElement("div");
  content.className = "vstack gap-4";
  const appendFields = (title, fields) => {
    const section = document.createElement("section");
    section.append(
      createTextElement("h3", title, "h6 border-bottom pb-2 mb-3"),
    );
    const fieldList = document.createElement("div");
    fieldList.className = "row";
    fields.forEach(([label, value]) =>
      fieldList.append(createField(label, value)),
    );
    section.append(fieldList);
    content.append(section);
  };

  appendFields("Datos personales y cuenta", [
    ["Nombres", `${persona.nombres ?? ""} ${persona.apellidos ?? ""}`.trim()],
    ["Cédula", persona.cedula],
    ["Correo", persona.correo],
    ["Teléfono", persona.telefono],
    ["Estado", persona.activo ? "Activo" : "Inactivo"],
    ["Roles", getRoleNames(persona.roles).join(", ")],
  ]);
  appendFields("Perfil docente", [
    ["Carrera", carrera?.nombre],
    ["Título de tercer nivel", perfilDocente.tituloTercerNivel],
    ["Título de cuarto nivel", perfilDocente.tituloCuartoNivel],
    ["Tipo de trabajo de titulación", perfilDocente.tipoTrabajoTitulacion],
  ]);

  const knowledgeSection = document.createElement("section");
  knowledgeSection.append(
    createTextElement(
      "h3",
      "Conocimientos y áreas",
      "h6 border-bottom pb-2 mb-3",
    ),
  );
  const areas = getAreas(reviewer);
  if (areas.length === 0) {
    knowledgeSection.append(
      createTextElement("p", "No hay conocimientos registrados.", "mb-0"),
    );
  } else {
    const list = document.createElement("div");
    list.className = "list-group";
    areas.forEach((area) => {
      const item = document.createElement("div");
      item.className = "list-group-item";
      item.append(createTextElement("div", getAreaName(area), "fw-semibold"));
      if (typeof area !== "string" && area.descripcion) {
        item.append(
          createTextElement("div", area.descripcion, "small text-muted mt-1"),
        );
      }
      list.append(item);
    });
    knowledgeSection.append(list);
  }
  content.append(knowledgeSection);

  appendFields("Carga de revisión", [
    ["Asignaciones registradas", cargaRevision.total],
    ["Pendientes", cargaRevision.pendientes],
    ["Asignadas", cargaRevision.asignadas],
  ]);

  return content;
};

const showReviewerDetails = (reviewer) => {
  const fullName =
    `${reviewer.persona.nombres ?? ""} ${reviewer.persona.apellidos ?? ""}`.trim();
  elements.detailModalTitle.textContent = "Información del docente revisor";
  elements.detailModalSubtitle.textContent = `${fullName} · ${displayValue(reviewer.persona.cedula)}`;
  elements.detailModalContent.replaceChildren(getReviewerDetail(reviewer));
  reviewerDetailsModal.show();
};

const renderInfoButton = (reviewer) => {
  const button = createTextElement(
    "button",
    "",
    "btn btn-sm btn-outline-secondary d-inline-flex align-items-center justify-content-center text-nowrap",
  );
  button.type = "button";
  button.append(
    createTextElement("i", "", "bi bi-person-vcard me-1"),
    document.createTextNode("Ver detalles"),
  );
  button.addEventListener("click", () => showReviewerDetails(reviewer));

  const cell = document.createElement("td");
  cell.className = "text-center align-middle";
  cell.append(button);
  return cell;
};

const renderReviewer = (reviewer) => {
  const row = document.createElement("tr");

  const nameCell = document.createElement("td");
  nameCell.append(
    createTextElement(
      "div",
      `${reviewer.persona.nombres} ${reviewer.persona.apellidos}`.trim(),
      "fw-semibold",
    ),
  );
  const identityCell = createTextElement(
    "td",
    displayValue(reviewer.persona.cedula),
  );
  const emailCell = createTextElement(
    "td",
    displayValue(reviewer.persona.correo),
  );

  const actionCell = document.createElement("td");
  actionCell.className = "text-center align-middle";
  const selected = revisorSeleccionado?.usuario.id === reviewer.usuario.id;
  const selectButton = createTextElement(
    "button",
    "",
    selected
      ? "btn btn-sm btn-success d-inline-flex align-items-center justify-content-center text-nowrap"
      : "btn btn-sm btn-outline-primary d-inline-flex align-items-center justify-content-center text-nowrap",
  );
  selectButton.type = "button";
  selectButton.append(
    createTextElement("i", "", selected ? "bi bi-check2 me-1" : "bi bi-person-plus me-1"),
    document.createTextNode(selected ? "Seleccionado" : "Seleccionar"),
  );
  selectButton.setAttribute("aria-pressed", String(selected));
  selectButton.addEventListener("click", () => selectRevisor(reviewer));
  actionCell.append(selectButton);

  row.append(
    nameCell,
    identityCell,
    emailCell,
    renderInfoButton(reviewer),
    actionCell,
  );
  return row;
};

const renderSelectedRevisor = () => {
  elements.selectedReviewer.replaceChildren();

  if (!revisorSeleccionado) {
    const empty = document.createElement("div");
    empty.className = "text-center py-4";
    empty.append(
      createTextElement("i", "", "bi bi-person-circle display-4 text-muted"),
      createTextElement(
        "p",
        "No has seleccionado un revisor.",
        "text-muted mt-2 mb-0",
      ),
    );
    elements.selectedReviewer.append(empty);
    elements.assignButton.disabled = true;
    return;
  }

  const { persona, perfilDocente, carrera } = revisorSeleccionado;
  elements.selectedReviewer.append(
    createTextElement(
      "div",
      `${persona.nombres} ${persona.apellidos}`.trim(),
      "fw-semibold",
    ),
    createTextElement("div", persona.cedula, "small text-muted"),
    createTextElement("div", persona.correo, "small"),
    createTextElement("div", displayValue(carrera?.nombre), "small mt-2"),
    createTextElement(
      "div",
      displayValue(perfilDocente.tituloTercerNivel),
      "small",
    ),
  );
  elements.assignButton.disabled = false;
};

function selectRevisor(revisor) {
  revisorSeleccionado =
    revisorSeleccionado?.usuario.id === revisor.usuario.id ? null : revisor;
  renderSelectedRevisor();
  renderRevisores();
}

function renderRevisores() {
  const visibleReviewers = revisores.filter(matchesFilters);
  const rows = visibleReviewers.map(renderReviewer);
  elements.tableBody.replaceChildren(...rows);
  elements.total.textContent = `${visibleReviewers.length} de ${revisores.length} revisores`;
  elements.emptyState.classList.toggle("d-none", visibleReviewers.length > 0);
}

const handleConfirmAssignment = async () => {
  if (!revisorSeleccionado || !propuesta) return;

  const confirmed = await alertUI.confirm({
    title: "Confirmar asignación",
    message: `¿Asignar la propuesta a ${revisorSeleccionado.persona.nombres} ${revisorSeleccionado.persona.apellidos}?`,
    confirmText: "Asignar",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  elements.assignButton.disabled = true;
  const originalButtonContent = elements.assignButton.innerHTML;
  elements.assignButton.innerHTML =
    '<span class="spinner-border spinner-border-sm me-1" aria-hidden="true"></span>Asignando...';

  try {
    await asignacionService.create({
      propuestaId: propuesta.id,
      usuarioId: revisorSeleccionado.usuario.id,
    });

    await alertUI.success("Propuesta asignada correctamente.");
    window.location.href = "/Asignacion";
  } catch (error) {
    console.error("Error al asignar la propuesta:", error);
    await alertUI.error(
      error.userMessage ??
        error.message ??
        "No fue posible asignar la propuesta.",
    );
  } finally {
    elements.assignButton.innerHTML = originalButtonContent;
    elements.assignButton.disabled = !revisorSeleccionado;
  }
};

const init = async () => {
  if (!app) return;

  reviewerDetailsModal = bootstrap.Modal.getOrCreateInstance(
    elements.detailModal,
  );
  elements.backLink.href = "/Asignacion";
  elements.errorBackLink.href = elements.backLink.href;

  if (!Number.isInteger(proposalId) || proposalId <= 0) {
    showError("Falta un identificador válido de propuesta.");
    return;
  }

  try {
    const result = await loadAssignmentPageData(proposalId);
    propuesta = result.proposal;
    revisores = result.reviewers;

    if (!propuesta) {
      throw new Error("No se encontró la propuesta solicitada.");
    }

    if (result.missingProfiles > 0) {
      elements.missingProfileNotice.textContent = `${result.missingProfiles} usuario(s) con rol Revisor no tienen un perfil docente asociado y no pueden seleccionarse.`;
      elements.missingProfileNotice.classList.remove("d-none");
    }

    renderPropuesta(propuesta);
    populateFilters();
    renderSelectedRevisor();
    renderRevisores();

    elements.search.addEventListener("input", renderRevisores);
    elements.workType.addEventListener("change", renderRevisores);
    elements.career.addEventListener("change", renderRevisores);
    elements.area.addEventListener("change", renderRevisores);
    elements.assignButton.addEventListener("click", handleConfirmAssignment);

    elements.loading.classList.add("d-none");
    elements.content.classList.remove("d-none");
  } catch (error) {
    console.error("Error al cargar los datos de asignación:", error);
    showError(
      error.userMessage ??
        error.message ??
        "No fue posible cargar la asignación.",
    );
  }
};

export default { init };
