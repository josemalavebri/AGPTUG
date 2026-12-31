// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import revisionesFilterComponent from "./revisionesFilterComponent.js";
import revisionesListComponent from "./revisionesListComponent.js";
import revisionService from "../../../services/revisionAcademica/revisionService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./revisionesDom.js";
import errors from "../../../infrastructure/errors.js";
import sorting from "../../../components/data/sorting.js";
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
    revisionService: options.revisionService ?? revisionService,
    alertUI: options.alertUI ?? alertUI,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.registeringRevision = false;
  context.state.modal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.revisionModalElement);
  context.state.approvalModal = context.dom.approvalModalElement ? context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.approvalModalElement) : null;
  context.state.revisiones = [];
  context.state.revisionSeleccionada = null;
  context.state.revisionPendienteAprobacion = null;
  context.state.estadosRevision = {
    1: {
      nombre: "Pendiente",
      titulo: "Registrar revisión pendiente",
      descripcion: "Registra la observación correspondiente a esta revisión.",
      boton: "btn-secondary"
    },
    3: {
      nombre: "Cambio de revisor",
      titulo: "Solicitar cambio de revisor",
      descripcion: "Indica por qué solicitas que se te reasigne esta propuesta.",
      boton: "btn-warning"
    },
    5: {
      nombre: "Aprobado",
      titulo: "Aprobar propuesta",
      descripcion: "Registra la observación correspondiente a la aprobación.",
      boton: "btn-success"
    },
    6: {
      nombre: "Rechazado",
      titulo: "Rechazar propuesta",
      descripcion: "Indica los motivos del rechazo de la propuesta.",
      boton: "btn-danger"
    }
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.app && dom.revisionTableBody && dom.revisionModalElement && dom.observationInput && dom.observationError && dom.characterCount && dom.confirmButton && dom.modalTitle && dom.modalDescription) &&
    revisionesFilterComponent.validateDom(dom.components.revisionesFilterComponent) &&
    revisionesListComponent.validateDom(dom.components.revisionesListComponent);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const registerRevision = async (context) => {
  let reloaded = true;
  if (!context.state.revisionSeleccionada)
    return false;
  const observacion = context.dom.observationInput.value.trim();
  if (!observacion) {
    context.dom.observationError.textContent = "La observación es obligatoria.";
    context.dom.observationError.classList.remove("d-none");
    context.dom.observationInput.focus();
    return false;
  }
  const { asignacionId, versionPropuestaId, estadoRevisionId } = context.state.revisionSeleccionada;
  const request = {
    versionPropuestaId,
    estadoRevisionId,
    observacion
  };
  try {
    context.dom.confirmButton.disabled = true;
    context.dom.confirmButton.innerHTML = `
<span class="spinner-border spinner-border-sm me-1"></span>
Guardando...
`;
    if (estadoRevisionId === 3) {
      await context.dependencies.revisionService.requestReviewerChange(asignacionId, request);
    }
    else {
      await context.dependencies.revisionService.create(asignacionId, request);
    }
    const debeAbrirAprobacion = estadoRevisionId === 5;
    const revisionAprobada = context.state.revisionPendienteAprobacion;
    if (debeAbrirAprobacion && revisionAprobada) {
      initApprovalAfterRevisionEvent(context, revisionAprobada);
      context.state.modal.hide();
      reloaded = (await loadRevisiones(context))?.success !== false;
      return { success: true, reloaded, needsApproval: true };
    }
    context.state.modal.hide();
    reloaded = (await loadRevisiones(context))?.success !== false;
    await context.dependencies.alertUI.success("La revisión se registró correctamente.");
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => context.dependencies.showValidationErrors(context.dom.revisionModalElement, error, {
        observacion: context.dom.observationInput
      }) });
  }
  finally {
    context.dom.confirmButton.disabled = false;
    context.dom.confirmButton.textContent = "Confirmar";
  }
  return { success: true, reloaded };
};

const clearModal = (context) => {
  context.state.revisionSeleccionada = null;
  context.dom.observationInput.value = "";
  context.dom.observationError.classList.add("d-none");
  context.dom.characterCount.textContent = "0 / 1000";
  context.dom.confirmButton.disabled = false;
  context.dom.confirmButton.textContent = "Confirmar";
  context.dom.confirmButton.className = "btn";
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderRevisions = (context) => {
  const revisionesFiltradas = revisionesFilterComponent.filterRevisions(context.components.revisionFilter, context.state.revisiones);
  pagination.render(context, revisionesFiltradas, revisionesListComponent.render.bind(null, context.components.revisionList));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const openStateModal = (context, revision, estadoRevisionId) => {
  const estado = context.state.estadosRevision[estadoRevisionId];
  if (!estado)
    return;
  context.state.revisionSeleccionada = {
    asignacionId: revision.asignacionId,
    versionPropuestaId: revision.versionPropuestaId,
    estadoRevisionId
  };
  context.state.revisionPendienteAprobacion = estadoRevisionId === 5 ? revision : null;
  context.dom.modalTitle.textContent = estado.titulo;
  context.dom.modalDescription.textContent = estado.descripcion;
  context.dom.observationInput.value = "";
  context.dom.observationError.classList.add("d-none");
  context.dom.characterCount.textContent = "0 / 1000";
  context.dom.confirmButton.className = `btn ${estado.boton}`;
  context.dom.confirmButton.textContent = "Confirmar";
  context.dom.confirmButton.disabled = false;
  context.state.modal.show();
};

const openApprovalVersionModal = (context, revision) => {
  if (!context.state.approvalModal) {
    return;
  }
  const propuestaIdInput = context.dom.approvalPropuestaIdElement;
  const versionActualInput = context.dom.approvalVersionActualIdElement;
  if (propuestaIdInput) {
    propuestaIdInput.value = revision.propuestaId ?? "";
  }
  if (versionActualInput) {
    versionActualInput.value = revision.versionPropuestaId ?? "";
  }
  context.state.approvalModal.show();
};

const loadRevisiones = async (context) => {
  try {
    const { current, value: revisiones } = await sorting.latest(context.sorting,
      () => context.dependencies.revisionService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(revisiones))
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    context.state.revisiones = revisiones;
    renderRevisions(context);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleOpenApprovalAfterRevision = async (context, revisionAprobada) => {
  try {
    clearModal(context);
    openApprovalVersionModal(context, revisionAprobada);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleRevisionTableBodyClick = async (context, event) => {
  try {
    const button = event.target.closest('[data-action="update-state"]');
    if (!button)
      return false;
    const row = button.closest("[data-revision-id]");
    const revisionId = Number(row?.dataset.revisionId);
    const estadoRevisionId = Number(button.dataset.stateId);
    if (!revisionId || !context.state.estadosRevision[estadoRevisionId])
      return false;
    const revision = context.state.revisiones.find((item) => item.id === revisionId);
    if (!revision)
      return false;
    openStateModal(context, revision, estadoRevisionId);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleObservationInput = async (context) => {
  try {
    const length = context.dom.observationInput.value.length;
    context.dom.characterCount.textContent = `${length} / 1000`;
    if (context.dom.observationInput.value.trim()) {
      context.dom.observationError.classList.add("d-none");
    }
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleConfirmClick = async (context, ...args) => {
  if (context.state.registeringRevision)
    return { success: false, reason: "busy" };
  context.state.registeringRevision = true;
  try {
    return await registerRevision(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
  finally {
    context.state.registeringRevision = false;
  }
};

const handleResetRevisionModal = async (context, ...args) => {
  try {
    return await clearModal(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initResetRevisionModalEvent = (context) => {
  context.dom.revisionModalElement.addEventListener("hidden.bs.modal", handleResetRevisionModal.bind(null, context));
  return true;
};

const initEvents = (context) => {
  revisionesFilterComponent.initEvents(context.components.revisionFilter, renderRevisions.bind(null, context));
  initRevisionTableBodyClickEvent(context);
  initObservationInputEvent(context);
  initConfirmButtonClickEvent(context);
  initResetRevisionModalEvent(context);
  return true;
};

const initApprovalAfterRevisionEvent = (context, revisionAprobada) => {
  context.dom.revisionModalElement.addEventListener("hidden.bs.modal", handleOpenApprovalAfterRevision.bind(null, context, revisionAprobada), { once: true });
  return true;
};

const initRevisionTableBodyClickEvent = (context) => {
  context.dom.revisionTableBody.addEventListener("click", handleRevisionTableBodyClick.bind(null, context));
  return true;
};

const initObservationInputEvent = (context) => {
  context.dom.observationInput.addEventListener("input", handleObservationInput.bind(null, context));
  return true;
};

const initConfirmButtonClickEvent = (context) => {
  context.dom.confirmButton.addEventListener("click", handleConfirmClick.bind(null, context));
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.revisionFilter = revisionesFilterComponent.init(context.dom.components.revisionesFilterComponent, context.dependencies, context.onError);
  if (!context.components.revisionFilter)
    return false;
  context.components.revisionList = revisionesListComponent.init(context.dom.components.revisionesListComponent, context.dependencies, context.onError);
  if (!context.components.revisionList)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  if (!context.dom.app)
    return false;
  context.sorting = sorting.initPage(context.dependencies.root, loadRevisiones.bind(null, context), "#resetFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  return await loadRevisiones(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initRevisionesPageDom(dependencies.root);
  if (!validateDom(dom))
    return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  initializeState(context);
  if (!initComponents(context))
    return { success: false, reason: "dom" };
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
