// ======================================================
// IMPORTACIONES
// ======================================================


import pagination from "../../../components/data/localPagination.js";
import { normalizeSearchText } from "../../../utils/presentation/text.js";
import { setText as writeText } from "../../../utils/interaction/dom.js";
import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
import asignacionService from "../../../services/revisionAcademica/asignacionService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import pageDom from "./asignacionesDom.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const getDependencies = (options) => {
  const browser = options.browser ?? globalThis.window;
  return {
    root: options.root ?? browser?.document,
    browser,
    bootstrap: options.bootstrap ?? browser?.bootstrap,
    handleError: options.handleError,
    propuestaService: options.propuestaService ?? propuestaService,
    usuarioService: options.usuarioService ?? usuarioService,
    perfilDocenteService: options.perfilDocenteService ?? perfilDocenteService,
    asignacionService: options.asignacionService ?? asignacionService,
    alertUI: options.alertUI ?? alertUI
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.assigningReviewer = false;
  context.state.searchParams = new URLSearchParams(context.dependencies.browser.location.search);
  context.state.proposalId = Number(context.state.searchParams.get("propuestaId"));
  context.state.CAREER_NAMES = new Map([
    [1, "Sistemas"],
    [2, "Software"],
  ]);
  context.state.propuesta = null;
  context.state.revisores = [];
  context.state.revisorSeleccionado = null;
  context.state.reviewerDetailsModal = null;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.app && (dom.elements && Object.values(dom.elements).every(Boolean)) && dom.appRoot);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const normalizeCedula = (context, value) => {
  return String(value ?? "").replace(/\D/g, "");
};

const getRoleNames = (context, roles = []) => {
  return roles
    .map((role) => (typeof role === "string" ? role : role.nombre))
    .filter(Boolean);
};

const displayValue = (context, value) => {
  return value === null || value === undefined || value === ""
    ? "No registrado"
    : String(value);
};

const getVersionActual = (context, item) => {
  return item.versionActual ??
    item.versiones?.find((version) => version.esActual) ??
    {};
};

const getAreas = (context, revisor) => {
  return revisor.perfilDocente.areasConocimiento ?? [];
};

const getAreaName = (context, area) => {
  return (typeof area === "string" ? area : area.nombre);
};

const getCareer = (context, usuario) => {
  const id = usuario.carreraId;
  return id ? { id, nombre: context.state.CAREER_NAMES.get(Number(id)) ?? `Carrera ${id}` } : null;
};

const isReviewer = (context, usuario) => {
  return usuario.activo && (usuario.roles ?? []).some((role) => normalizeSearchText(role) === "revisor");
};

const populateFilter = (context, select, values, placeholder) => {
  const uniqueValues = new Map();
  values.forEach(({ id, name }) => {
    if (name &&
      id !== null &&
      id !== undefined &&
      !uniqueValues.has(String(id))) {
      uniqueValues.set(String(id), name);
    }
  });
  select.replaceChildren(new Option(placeholder, ""));
  [...uniqueValues.entries()]
    .sort((left, right) => left[1].localeCompare(right[1], "es"))
    .forEach(([id, name]) => select.add(new Option(name, id)));
  return true;
};

const populateFilters = (context) => {
  populateFilter(context, context.dom.elements.workType, context.state.revisores.map(({ perfilDocente }) => ({
    id: perfilDocente.tipoTrabajoTitulacionId ?? perfilDocente.tipoTrabajoTitulacion,
    name: perfilDocente.tipoTrabajoTitulacion
  })), "Todos los tipos");
  populateFilter(context, context.dom.elements.career, context.state.revisores.map(({ carrera }) => ({
    id: carrera?.id,
    name: carrera?.nombre
  })), "Todas las carreras");
  populateFilter(context, context.dom.elements.area, context.state.revisores.flatMap((revisor) => getAreas(context, revisor).map((area) => ({
    id: typeof area === "string" ? area : (area.id ?? area.nombre),
    name: getAreaName(context, area)
  }))), "Todas las áreas");
  return true;
};

const matchesFilters = (context, revisor) => {
  const persona = revisor.persona;
  const perfil = revisor.perfilDocente;
  const query = normalizeSearchText(context.dom.elements.search.value);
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
    ...getAreas(context, revisor).map(getAreaName.bind(null, context)),
  ].filter(Boolean).map(normalize.bind(null, context)).join(" ");
  const selectedWorkType = context.dom.elements.workType.value;
  const selectedCareer = context.dom.elements.career.value;
  const selectedArea = context.dom.elements.area.value;
  const hasSelectedArea = getAreas(context, revisor).some((area) => String(typeof area === "string" ? area : (area.id ?? area.nombre)) === selectedArea);
  return ((!query || searchableText.includes(query)) &&
    (!selectedWorkType ||
      String(perfil.tipoTrabajoTitulacionId ?? perfil.tipoTrabajoTitulacion) ===
        selectedWorkType) &&
    (!selectedCareer || String(revisor.carrera?.id) === selectedCareer) &&
    (!selectedArea || hasSelectedArea));
};

const getReviewerDetail = (context, reviewer) => {
  const { persona, perfilDocente, carrera, cargaRevision } = reviewer;
  const content = context.dependencies.root.createElement("div");
  content.className = "vstack gap-4";
  const appendFields = (title, fields) => {
    const section = context.dependencies.root.createElement("section");
    section.append(createTextElement(context, "h3", title, "h6 border-bottom pb-2 mb-3"));
    const fieldList = context.dependencies.root.createElement("div");
    fieldList.className = "row";
    fields.forEach(([label, value]) => fieldList.append(createField(context, label, value)));
    section.append(fieldList);
    content.append(section);
  };
  appendFields("Datos personales y cuenta", [
    ["Nombres", `${persona.nombres ?? ""} ${persona.apellidos ?? ""}`.trim()],
    ["Cédula", persona.cedula],
    ["Correo", persona.correo],
    ["Teléfono", persona.telefono],
    ["Estado", persona.activo ? "Activo" : "Inactivo"],
    ["Roles", getRoleNames(context, persona.roles).join(", ")],
  ]);
  appendFields("Perfil docente", [
    ["Carrera", carrera?.nombre],
    ["Título de tercer nivel", perfilDocente.tituloTercerNivel],
    ["Título de cuarto nivel", perfilDocente.tituloCuartoNivel],
    ["Tipo de trabajo de titulación", perfilDocente.tipoTrabajoTitulacion],
  ]);
  const knowledgeSection = context.dependencies.root.createElement("section");
  knowledgeSection.append(createTextElement(context, "h3", "Conocimientos y áreas", "h6 border-bottom pb-2 mb-3"));
  const areas = getAreas(context, reviewer);
  if (areas.length === 0) {
    knowledgeSection.append(createTextElement(context, "p", "No hay conocimientos registrados.", "mb-0"));
  }
  else {
    const list = context.dependencies.root.createElement("div");
    list.className = "list-group";
    areas.forEach((area) => {
      const item = context.dependencies.root.createElement("div");
      item.className = "list-group-item";
      item.append(createTextElement(context, "div", getAreaName(context, area), "fw-semibold"));
      if (typeof area !== "string" && area.descripcion) {
        item.append(createTextElement(context, "div", area.descripcion, "small text-muted mt-1"));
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

const selectRevisor = (context, revisor) => {
  context.state.revisorSeleccionado = context.state.revisorSeleccionado?.usuario.id === revisor.usuario.id ? null : revisor;
  renderSelectedRevisor(context);
  renderRevisores(context, false);
  return true;
};

const showReviewerDetails = (context, reviewer) => {
  const fullName = `${reviewer.persona.nombres ?? ""} ${reviewer.persona.apellidos ?? ""}`.trim();
  context.dom.elements.detailModalTitle.textContent = "Información del docente revisor";
  context.dom.elements.detailModalSubtitle.textContent = `${fullName} · ${displayValue(context, reviewer.persona.cedula)}`;
  context.dom.elements.detailModalContent.replaceChildren(getReviewerDetail(context, reviewer));
  context.state.reviewerDetailsModal.show();
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const setText = (context, selector, value) => {
  return writeText(context.dom.bySelector[selector], displayValue(context, value));
};

const renderAssignmentLoading = (context, loading) => {
  context.dom.elements.loading.classList.toggle("d-none", !loading);
};

const renderPropuesta = (context, item) => {
  const version = getVersionActual(context, item);
  const participantes = (item.participantes ?? [])
    .map((persona) => `${persona.nombres ?? ""} ${persona.apellidos ?? ""}`.trim())
    .filter(Boolean);
  setText(context, "#tituloPropuesta", version.titulo ?? item.titulo);
  setText(context, "#sublineaInvestigacion", version.sublineaInvestigacion ?? version.nombreSublinea);
  setText(context, "#cicloAcademico", item.cicloAcademico);
  setText(context, "#participantesPropuesta", participantes.join(" · "));
  setText(context, "#objetivoGeneral", version.objetivoGeneral);
  setText(context, "#objetivosEspecificos", version.objetivosEspecificos);
  setText(context, "#alcance", version.alcance);
  setText(context, "#docenteAuspicia", item.docenteAuspicia ?? (item.tieneDocenteAuspiciante === false ? "No aplica" : null));
  setText(context, "#proyectoFci", item.nombreFci ?? (item.esProyectoFci === false ? "No aplica" : null));
};

const renderInfoButton = (context, reviewer) => {
  const button = createTextElement(context, "button", "", "btn btn-sm btn-ghost btn-ghost--row");
  button.type = "button";
  button.title = "Ver detalle";
  button.setAttribute("aria-label", "Ver detalle del revisor");
  const icon = createTextElement(context, "i", "", "bi bi-eye");
  icon.setAttribute("aria-hidden", "true");
  button.append(icon);
  initButtonClickEvent(context, button, reviewer);
  const cell = context.dependencies.root.createElement("td");
  cell.className = "text-center align-middle";
  cell.append(button);
  return cell;
};

const renderReviewer = (context, reviewer) => {
  const row = context.dependencies.root.createElement("tr");
  const nameCell = context.dependencies.root.createElement("td");
  nameCell.append(createTextElement(context, "div", `${reviewer.persona.nombres} ${reviewer.persona.apellidos}`.trim(), "fw-semibold"));
  const identityCell = createTextElement(context, "td", displayValue(context, reviewer.persona.cedula));
  const emailCell = createTextElement(context, "td", displayValue(context, reviewer.persona.correo));
  const actionCell = context.dependencies.root.createElement("td");
  actionCell.className = "text-center align-middle";
  const selected = context.state.revisorSeleccionado?.usuario.id === reviewer.usuario.id;
  const selectButton = createTextElement(context, "button", "", selected ? "btn btn-sm btn-success d-inline-flex align-items-center justify-content-center text-nowrap" : "btn btn-sm btn-outline-primary d-inline-flex align-items-center justify-content-center text-nowrap");
  selectButton.type = "button";
  selectButton.append(createTextElement(context, "i", "", selected ? "bi bi-check2 me-1" : "bi bi-person-plus me-1"), context.dependencies.root.createTextNode(selected ? "Seleccionado" : "Seleccionar"));
  selectButton.setAttribute("aria-pressed", String(selected));
  initSelectButtonClickEvent(context, selectButton, reviewer);
  actionCell.append(selectButton);
  row.append(nameCell, identityCell, emailCell, renderInfoButton(context, reviewer), actionCell);
  return row;
};

const renderSelectedRevisor = (context) => {
  context.dom.elements.selectedReviewer.replaceChildren();
  if (!context.state.revisorSeleccionado) {
    const empty = context.dependencies.root.createElement("div");
    empty.className = "text-center py-4";
    empty.append(createTextElement(context, "i", "", "bi bi-person-circle display-4 text-muted"), createTextElement(context, "p", "No has seleccionado un revisor.", "text-muted mt-2 mb-0"));
    context.dom.elements.selectedReviewer.append(empty);
    context.dom.elements.assignButton.disabled = true;
    return;
  }
  const { persona, perfilDocente, carrera } = context.state.revisorSeleccionado;
  context.dom.elements.selectedReviewer.append(createTextElement(context, "div", `${persona.nombres} ${persona.apellidos}`.trim(), "fw-semibold"), createTextElement(context, "div", persona.cedula, "small text-muted"), createTextElement(context, "div", persona.correo, "small"), createTextElement(context, "div", displayValue(context, carrera?.nombre), "small mt-2"), createTextElement(context, "div", displayValue(context, perfilDocente.tituloTercerNivel), "small"));
  context.dom.elements.assignButton.disabled = false;
};

const renderRevisores = (context, reset = true) => {
  const visibleReviewers = context.state.revisores.filter(matchesFilters.bind(null, context));
  pagination.render(context, visibleReviewers, items => {
    context.dom.elements.tableBody.replaceChildren(...items.map(renderReviewer.bind(null, context)));
  }, { reset });
  context.dom.elements.total.textContent = `${visibleReviewers.length} de ${context.state.revisores.length} revisores`;
  context.dom.elements.emptyState.classList.toggle("d-none", visibleReviewers.length > 0);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const createTextElement = (context, tagName, text, className = "") => {
  const element = context.dependencies.root.createElement(tagName);
  element.textContent = text;
  if (className)
    element.className = className;
  return element;
};

const loadCandidateUsers = async (context) => {
  const users = new Map();
  for (let page = 1; ; page++) {
    const result = await context.dependencies.usuarioService.getAll({ page, pageSize: 100, tienePerfilDocente: true });
    if (!result || !Array.isArray(result.items) || !Number.isInteger(result.totalPages) || result.page !== page)
      throw errors.createClientError(new Error("La respuesta de usuarios candidatos no es válida."));
    for (const user of result.items)
      users.set(user.id, user);
    if (page >= result.totalPages)
      return [...users.values()];
  }
};

const loadAssignmentPageData = async (context, id) => {
  const [proposal, users, profiles, assignments] = await Promise.all([
    context.dependencies.propuestaService.getById(id),
    loadCandidateUsers(context),
    context.dependencies.perfilDocenteService.getAll(),
    context.dependencies.asignacionService.getAll(),
  ]);
  const profilesByCedula = new Map((profiles ?? []).map((profile) => [
    normalizeCedula(context, profile.cedula),
    profile,
  ]));
  const reviewerUsers = (users ?? []).filter(isReviewer.bind(null, context));
  let missingProfiles = 0;
  const reviewers = await Promise.all(reviewerUsers.map(async (user) => {
    const profileSummary = profilesByCedula.get(normalizeCedula(context, user.cedula));
    if (!profileSummary) {
      missingProfiles += 1;
      return null;
    }
    const [userDetails, profileDetails] = await Promise.all([
      context.dependencies.usuarioService.getById(user.id),
      context.dependencies.perfilDocenteService.getById(profileSummary.id),
    ]);
    const persona = { ...user, ...userDetails };
    const matchingAssignments = (assignments ?? []).filter((assignment) => Number(assignment.usuarioId) === Number(user.id));
    return {
      usuario: persona,
      persona,
      perfilDocente: { ...profileSummary, ...profileDetails },
      carrera: getCareer(context, persona),
      cargaRevision: {
        total: matchingAssignments.length,
        pendientes: matchingAssignments.filter((assignment) => Number(assignment.estadoAsignacionId) === 1).length,
        asignadas: matchingAssignments.filter((assignment) => Number(assignment.estadoAsignacionId) === 2).length
      }
    };
  }));
  return {
    proposal,
    reviewers: reviewers.filter(Boolean),
    missingProfiles
  };
};

const createField = (context, label, value) => {
  const field = context.dependencies.root.createElement("div");
  field.className = "col-sm-6 mb-3";
  field.append(createTextElement(context, "div", label, "small text-muted"), createTextElement(context, "div", displayValue(context, value), "fw-medium"));
  return field;
};

const handleConfirmAssignment = async (context) => {
  if (!context.state.revisorSeleccionado || !context.state.propuesta)
    return false;
  const confirmed = await context.dependencies.alertUI.confirm({
    title: "Confirmar asignación",
    message: `¿Asignar la propuesta a ${context.state.revisorSeleccionado.persona.nombres} ${context.state.revisorSeleccionado.persona.apellidos}?`,
    confirmText: "Asignar",
    cancelText: "Cancelar"
  });
  if (!confirmed)
    return false;
  context.dom.elements.assignButton.disabled = true;
  const originalButtonContent = context.dom.elements.assignButton.innerHTML;
  context.dom.elements.assignButton.innerHTML = "<span class=\"spinner-border spinner-border-sm me-1\" aria-hidden=\"true\"></span>Asignando...";
  try {
    await context.dependencies.asignacionService.create({
      propuestaId: context.state.propuesta.id,
      usuarioId: context.state.revisorSeleccionado.usuario.id
    });
    await context.dependencies.alertUI.success("Propuesta asignada correctamente.");
    context.dependencies.browser.location.href = "/Asignacion";
  }
  catch (error) {
    return context.onError(error);
  }
  finally {
    context.dom.elements.assignButton.innerHTML = originalButtonContent;
    context.dom.elements.assignButton.disabled = !context.state.revisorSeleccionado;
  }
  return { success: true };
};

const handleSelectReviewer = async (context, reviewer) => {
  try {
    return await showReviewerDetails(context, reviewer);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleSelectClick = async (context, reviewer) => {
  try {
    return await selectRevisor(context, reviewer);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleSearchInput = async (context, ...args) => {
  try {
    return await renderRevisores(context);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleAssignClick = async (context, ...args) => {
  if (context.state.assigningReviewer)
    return { success: false, reason: "busy" };
  context.state.assigningReviewer = true;
  try {
    return await handleConfirmAssignment(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
  finally {
    context.state.assigningReviewer = false;
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initButtonClickEvent = (context, button, reviewer) => {
  button.addEventListener("click", handleSelectReviewer.bind(null, context, reviewer));
  return true;
};

const initSelectButtonClickEvent = (context, selectButton, reviewer) => {
  selectButton.addEventListener("click", handleSelectClick.bind(null, context, reviewer));
  return true;
};

const initSearchInputEvent = (context) => {
  context.dom.elements.search.addEventListener("input", handleSearchInput.bind(null, context));
  return true;
};

const initWorkTypeChangeEvent = (context) => {
  context.dom.elements.workType.addEventListener("change", handleSearchInput.bind(null, context));
  return true;
};

const initCareerChangeEvent = (context) => {
  context.dom.elements.career.addEventListener("change", handleSearchInput.bind(null, context));
  return true;
};

const initAreaChangeEvent = (context) => {
  context.dom.elements.area.addEventListener("change", handleSearchInput.bind(null, context));
  return true;
};

const initAssignButtonClickEvent = (context) => {
  context.dom.elements.assignButton.addEventListener("click", handleAssignClick.bind(null, context));
  return true;
};

const initEvents = (context) => {
  initSearchInputEvent(context);
  initWorkTypeChangeEvent(context);
  initCareerChangeEvent(context);
  initAreaChangeEvent(context);
  initAssignButtonClickEvent(context);
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeAssignmentView = (context) => {
  context.state.reviewerDetailsModal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.elements.detailModal);
  context.dom.elements.backLink.href = "/Asignacion";
  context.dom.elements.errorBackLink.href = context.dom.elements.backLink.href;
  return true;
};

const renderAssignment = (context, result) => {
  if (result.missingProfiles > 0) {
    context.dom.elements.missingProfileNotice.textContent = `${result.missingProfiles} usuario(s) con rol Revisor no tienen un perfil docente asociado y no pueden seleccionarse.`;
    context.dom.elements.missingProfileNotice.classList.remove("d-none");
  }
  renderPropuesta(context, context.state.propuesta);
  populateFilters(context);
  renderSelectedRevisor(context);
  renderRevisores(context);
  context.dom.elements.content.classList.remove("d-none");
};

const loadAssignment = async (context) => {
  try {
    if (!Number.isInteger(context.state.proposalId) || context.state.proposalId <= 0)
      throw errors.createClientError(new Error("El identificador de la propuesta no es válido."));
    const result = await loadAssignmentPageData(context, context.state.proposalId);
    context.state.propuesta = result.proposal;
    context.state.revisores = result.reviewers;
    if (!context.state.propuesta)
      throw errors.createClientError(new Error("No se encontró la propuesta solicitada."));
    renderAssignment(context, result);
    return { success: true };
  }
  finally {
    renderAssignmentLoading(context, false);
  }
};

const initializePage = async (context) => {
  initializeAssignmentView(context);
  initEvents(context);
  return await loadAssignment(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initAsignarRevisorPageDom(dependencies.root);
  if (!validateDom(dom))
    return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  initializeState(context);
  const result = await initializePage(context);
  if (result === false || result === null)
    return { success: false, reason: "initialization" };
  else if (result?.success === false)
    return result;
  return { success: true };
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePageFlow(dependencies);
    return result;
  }
  catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
