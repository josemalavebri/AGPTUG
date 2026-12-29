// ======================================================
// IMPORTACIONES
// ======================================================

import { formatMediumDateTime } from "../../../../utils/presentation/date.js";
import { renderOptions, renderFieldError, clearFormValidation } from "../../../../components/ui/forms/formControls.js";
import revisionDetalleFormValidation from "./revisionDetalleFormValidation.js";
import revisionAsignacionComponent from "./revisionAsignacionComponent.js";
import revisionPropuestaComponent from "./revisionPropuestaComponent.js";
import revisionParticipantesComponent from "./revisionParticipantesComponent.js";
import revisionVersionesComponent from "./revisionVersionesComponent.js";
import revisionHistorialComponent from "./revisionHistorialComponent.js";
import revisionService from "../../../../services/revisionAcademica/revisionService.js";
import sublineasService from "../../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import showValidationErrors from "../../../../components/ui/forms/validationErrors.js";
import pageDom from "./detalleDom.js";
import errors from "../../../../infrastructure/errors.js";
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
    sublineasService: options.sublineasService ?? sublineasService,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.revisionModal = null;
  context.state.selectedReview = null;
  context.state.reviewOptions = {
    Cambio: {
      label: "Solicitar cambio de Revisor",
      badgeClass: "bg-warning text-dark"
    },
    "Pendiente-Estudiante": {
      label: "Pendiente del estudiante",
      badgeClass: "bg-info text-dark"
    },
    Aprobado: {
      label: "Aprobado",
      badgeClass: "bg-success"
    },
    Rechazado: {
      label: "Rechazado",
      badgeClass: "bg-danger"
    }
  };
  context.state.asignacionId = Number(context.dom.container?.dataset.asignacionId);
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.container && dom.revisionModalElement && dom.revisionForm && dom.approvalContinueButton && dom.approvalBackButton && dom.revisionActionInput && dom.revisionObservationInput && dom.revisionModalTitle && dom.revisionModalDescription && dom.revisionModalError && dom.approvalVersionStep && dom.approvalObservationStep && dom.revisionSubmitButton && dom.approvalSummary && dom.approvalSummaryTitle && (dom.approvalFields && Object.values(dom.approvalFields).every(Boolean)) && dom.approvalDocumentName && dom.approvalDownloadButton && dom.appRoot) &&
    revisionAsignacionComponent.validateDom(dom.components.revisionAsignacionComponent) &&
    revisionPropuestaComponent.validateDom(dom.components.revisionPropuestaComponent) &&
    revisionParticipantesComponent.validateDom(dom.components.revisionParticipantesComponent) &&
    revisionVersionesComponent.validateDom(dom.components.revisionVersionesComponent) &&
    revisionHistorialComponent.validateDom(dom.components.revisionHistorialComponent);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getLatestReviewState = (context, historial = []) => {
  if (!historial.length)
    return "Pendiente";
  const latest = historial
    .slice()
    .sort((a, b) => new Date(b.fechaRevision).getTime() -
    new Date(a.fechaRevision).getTime())[0];
  return latest.estadoRevision || "Pendiente";
};

const populateApprovalForm = async (context, version) => {
  const sublineas = await context.dependencies.sublineasService.getAll();
  const options = sublineas.map(({ id, nombre }) => ({ value: id, label: nombre }));
  renderOptions(context.dom.approvalFields.sublineaInvestigacion, options, {
    placeholder: { label: "Seleccione una sublínea" },
  });
  context.dom.approvalFields.sublineaInvestigacion.value = String(version.sublineaInvestigacionId ?? "");
  context.dom.approvalFields.titulo.value = version.titulo || "";
  context.dom.approvalFields.objetivoGeneral.value = version.objetivoGeneral || "";
  context.dom.approvalFields.objetivosEspecificos.value = version.objetivosEspecificos || "";
  context.dom.approvalFields.alcance.value = version.alcance || "";
  const hasDocument = Boolean(version.documento);
  context.dom.approvalDocumentName.textContent = version.documento || "No hay documento adjunto";
  context.dom.approvalDownloadButton.disabled = !hasDocument;
  return true;
};

const getApprovalFormData = (context) => {
  return ({
    sublineaInvestigacionId: Number(context.dom.approvalFields.sublineaInvestigacion.value),
    titulo: context.dom.approvalFields.titulo.value.trim(),
    objetivoGeneral: context.dom.approvalFields.objetivoGeneral.value.trim(),
    objetivosEspecificos: context.dom.approvalFields.objetivosEspecificos.value.trim(),
    alcance: context.dom.approvalFields.alcance.value.trim(),
    documento: context.state.selectedReview.version.documento || null
  });
};

const validateApprovalForm = (context) => {
  const validation = revisionDetalleFormValidation.validateVersion(getApprovalFormData(context));
  Object.entries(getApprovalFields(context)).forEach(([field, input]) => renderFieldState(input, validation[field]));
  return Object.keys(validation).length === 0;
};

const getApprovalFields = (context) => ({
  sublineaInvestigacionId: context.dom.approvalFields.sublineaInvestigacion,
  titulo: context.dom.approvalFields.titulo,
  objetivoGeneral: context.dom.approvalFields.objetivoGeneral,
  objetivosEspecificos: context.dom.approvalFields.objetivosEspecificos,
  alcance: context.dom.approvalFields.alcance
});

const renderFieldState = (input, message) => {
  renderFieldError(input, message ?? null);
  input.classList.toggle("is-valid", !message && Boolean(input.value.trim()));
};

const appendLocalHistory = (context, action, observation) => {
  const historyContainer = context.dom.historialContainerElement;
  if (!historyContainer)
    return false;
  const option = context.state.reviewOptions[action];
  if (!option)
    return false;
  const card = context.dependencies.root.createElement("div");
  card.className = "border rounded-3 p-3 mb-3";
  const header = context.dependencies.root.createElement("div");
  header.className =
    "d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2";
  const title = context.dependencies.root.createElement("span");
  title.className = "fw-semibold";
  title.textContent = option.label;
  const badge = context.dependencies.root.createElement("span");
  badge.className = `badge ${option.badgeClass}`;
  badge.textContent = action;
  header.append(title, badge);
  const date = context.dependencies.root.createElement("div");
  date.className = "small text-muted mb-2";
  date.textContent = formatMediumDateTime(new Date());
  const observationTitle = context.dependencies.root.createElement("div");
  observationTitle.className = "small fw-semibold mb-1";
  observationTitle.textContent = "Observación";
  const observationText = context.dependencies.root.createElement("p");
  observationText.className = "mb-0 text-break";
  observationText.textContent = observation;
  card.append(header, date, observationTitle, observationText);
  const emptyMessage = historyContainer.querySelector(".text-muted.small");
  if (emptyMessage && historyContainer.children.length === 1) {
    emptyMessage.remove();
  }
  historyContainer.prepend(card);
  return true;
};

const resetReviewModal = (context) => {
  context.dom.revisionForm.reset();
  clearFormValidation(context.dom.revisionForm);
  context.state.selectedReview = null;
  context.dom.approvalVersionStep.classList.add("d-none");
  context.dom.approvalObservationStep.classList.add("d-none");
  setSectionDisabled(context, context.dom.approvalVersionStep, false);
  setSectionDisabled(context, context.dom.approvalObservationStep, false);
  context.dom.approvalContinueButton.classList.add("d-none");
  context.dom.approvalBackButton.classList.add("d-none");
  context.dom.revisionSubmitButton.classList.remove("d-none");
  context.dom.approvalSummary.classList.add("d-none");
  clearModalError(context);
  return true;
};

const showContent = (context) => {
  context.dom.loading?.classList.add("d-none");
  context.dom.error?.classList.add("d-none");
  context.dom.content?.classList.remove("d-none");
  return true;
};

const setSectionDisabled = (context, section, disabled) => {
  section.querySelectorAll("input, select, textarea").forEach((field) => {
    field.disabled = disabled;
  });
  return true;
};

const showApprovalVersionStep = (context) => {
  context.dom.approvalVersionStep.classList.remove("d-none");
  context.dom.approvalObservationStep.classList.add("d-none");
  setSectionDisabled(context, context.dom.approvalVersionStep, false);
  setSectionDisabled(context, context.dom.approvalObservationStep, true);
  context.dom.approvalContinueButton.classList.remove("d-none");
  context.dom.approvalBackButton.classList.add("d-none");
  context.dom.revisionSubmitButton.classList.add("d-none");
  context.dom.revisionModalTitle.textContent = "Preparar versión definitiva";
  context.dom.revisionModalDescription.textContent = "Completa los datos que tendrá la versión 2 de la propuesta.";
  return true;
};

const showApprovalObservationStep = (context) => {
  context.dom.approvalVersionStep.classList.add("d-none");
  context.dom.approvalObservationStep.classList.remove("d-none");
  setSectionDisabled(context, context.dom.approvalVersionStep, true);
  setSectionDisabled(context, context.dom.approvalObservationStep, false);
  context.dom.approvalContinueButton.classList.add("d-none");
  context.dom.approvalBackButton.classList.remove("d-none");
  context.dom.revisionSubmitButton.classList.remove("d-none");
  context.dom.revisionModalTitle.textContent = "Confirmar aprobación";
  context.dom.revisionModalDescription.textContent = "Registra la observación que acompañará la aprobación de la propuesta.";
  context.dom.revisionObservationInput.focus();
  return true;
};

const showObservationOnly = (context) => {
  context.dom.approvalVersionStep.classList.add("d-none");
  context.dom.approvalObservationStep.classList.remove("d-none");
  setSectionDisabled(context, context.dom.approvalVersionStep, true);
  setSectionDisabled(context, context.dom.approvalObservationStep, false);
  context.dom.approvalContinueButton.classList.add("d-none");
  context.dom.approvalBackButton.classList.add("d-none");
  context.dom.revisionSubmitButton.classList.remove("d-none");
  context.dom.revisionModalTitle.textContent = context.state.reviewOptions[context.state.selectedReview.action].label;
  context.dom.revisionModalDescription.textContent = `Registra la observación correspondiente a la versión ${context.state.selectedReview.numeroVersion}.`;
  return true;
};

const showServerErrors = (context, validationErrors) => {
  return context.dependencies.showValidationErrors(context.dom.revisionForm, validationErrors, {
    sublineaInvestigacionId: context.dom.approvalFields.sublineaInvestigacion,
    titulo: context.dom.approvalFields.titulo,
    objetivoGeneral: context.dom.approvalFields.objetivoGeneral,
    objetivosEspecificos: context.dom.approvalFields.objetivosEspecificos,
    alcance: context.dom.approvalFields.alcance,
    observacion: context.dom.revisionObservationInput
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderLoading = (context, loading) => {
  context.dom.loading?.classList.toggle("d-none", !loading);
  if (!loading)
    return;
  context.dom.error?.classList.add("d-none");
  context.dom.content?.classList.add("d-none");
};

const renderDetail = (context, detalle) => {
  revisionAsignacionComponent.render(context.components.revisionAsignacionComponent, detalle.asignacion);
  revisionPropuestaComponent.render(context.components.revisionPropuestaComponent, detalle.propuesta);
  revisionParticipantesComponent.render(context.components.revisionParticipantesComponent, detalle.propuesta.participantes);
  const estadoRevision = getLatestReviewState(context, detalle.historial);
  revisionVersionesComponent.render(context.components.revisionVersionesComponent, detalle.versiones, estadoRevision, openReviewModal.bind(null, context));
  revisionHistorialComponent.render(context.components.revisionHistorialComponent, detalle.historial);
};

const showModalError = (context, message) => {
  context.dom.revisionModalError.textContent = message;
  context.dom.revisionModalError.classList.remove("d-none");
  return true;
};

const clearModalError = (context) => {
  context.dom.revisionModalError.textContent = "";
  context.dom.revisionModalError.classList.add("d-none");
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const openReviewModal = (context, review) => {
  if (!context.state.revisionModal)
    return;
  const option = context.state.reviewOptions[review.action];
  if (!option)
    return;
  context.state.selectedReview = { ...review };
  context.dom.revisionForm.reset();
  clearModalError(context);
  context.dom.approvalSummary.classList.add("d-none");
  context.dom.approvalSummaryTitle.textContent = "";
  context.dom.revisionActionInput.value = review.action;
  context.dom.revisionObservationInput.value = "";
  if (review.action === "Aprobado") {
    showApprovalVersionStep(context);
    context.dom.approvalContinueButton.disabled = true;
    populateApprovalForm(context, review.version).catch(context.onError).finally(() => {
      context.dom.approvalContinueButton.disabled = false;
    });
  }
  else {
    showObservationOnly(context);
  }
  context.state.revisionModal.show();
};

const handleApprovalContinue = (context) => {
  clearModalError(context);
  if (!validateApprovalForm(context))
    return false;
  context.state.selectedReview.versionData = getApprovalFormData(context);
  context.dom.approvalSummaryTitle.textContent = context.state.selectedReview.versionData.titulo;
  context.dom.approvalSummary.classList.remove("d-none");
  showApprovalObservationStep(context);
  return true;
};

const handleApprovalBack = (context) => {
  clearModalError(context);
  showApprovalVersionStep(context);
  return true;
};

const handleReviewSubmit = async (context, event) => {
  event.preventDefault();
  const observation = context.dom.revisionObservationInput.value.trim();
  const action = context.dom.revisionActionInput.value;
  if (!context.state.selectedReview || !context.state.reviewOptions[action])
    return false;
  clearModalError(context);
  if (!observation) {
    renderFieldState(context.dom.revisionObservationInput,
      revisionDetalleFormValidation.validateObservation(observation));
    context.dom.revisionObservationInput.focus();
    return false;
  }
  const observationError = revisionDetalleFormValidation.validateObservation(observation);
  renderFieldState(context.dom.revisionObservationInput, observationError);
  if (observationError) return false;
  if (action === "Aprobado" && !context.state.selectedReview.versionData) {
    showModalError(context, "Primero debes completar el formulario de la versión 2.");
    return false;
  }
  if (action === "Aprobado") {
    return await handleApprovalSubmit(context, observation);
  }
  appendLocalHistory(context, action, observation);
  context.state.revisionModal.hide();
  return { success: true };
};

const handleApprovalSubmit = async (context, observation) => {
  context.dom.revisionSubmitButton.disabled = true;
  try {
    if (!context.state.selectedReview.versionPropuestaId) {
      const version = await context.dependencies.revisionService.createVersion(context.state.selectedReview.propuestaId, context.state.selectedReview.versionData);
      context.state.selectedReview.versionPropuestaId = version.id;
    }
    await context.dependencies.revisionService.create(context.state.selectedReview.asignacionId, {
      versionPropuestaId: context.state.selectedReview.versionPropuestaId,
      estadoRevisionId: context.state.selectedReview.estadoRevisionId,
      observacion: observation
    });
    appendLocalHistory(context, "Aprobado", observation);
    context.state.revisionModal.hide();
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => showServerErrors(context, error) });
  }
  finally {
    context.dom.revisionSubmitButton.disabled = false;
  }
  return { success: true };
};

const handleRevisionFormSubmit = async (context, ...args) => {
  if (context.state.pendingSubmissions.has("handleRevisionFormSubmit")) {
    args[0].preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleRevisionFormSubmit");
  try {
    return await handleReviewSubmit(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
  finally {
    context.state.pendingSubmissions.delete("handleRevisionFormSubmit");
  }
};

const handleApprovalContinueClick = async (context, ...args) => {
  try {
    return await handleApprovalContinue(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleApprovalBackClick = async (context, ...args) => {
  try {
    return await handleApprovalBack(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleRevisionModalElementHiddenBsModal = async (context, ...args) => {
  try {
    return await resetReviewModal(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initRevisionFormSubmitEvent = (context) => {
  context.dom.revisionForm?.addEventListener("submit", handleRevisionFormSubmit.bind(null, context));
  return true;
};

const initApprovalContinueButtonClickEvent = (context) => {
  context.dom.approvalContinueButton?.addEventListener("click", handleApprovalContinueClick.bind(null, context));
  return true;
};

const initApprovalBackButtonClickEvent = (context) => {
  context.dom.approvalBackButton?.addEventListener("click", handleApprovalBackClick.bind(null, context));
  return true;
};

const initRevisionModalElementHiddenBsModalEvent = (context) => {
  context.dom.revisionModalElement?.addEventListener("hidden.bs.modal", handleRevisionModalElementHiddenBsModal.bind(null, context));
  return true;
};

const initEvents = (context) => {
  initRevisionFormSubmitEvent(context);
  initApprovalContinueButtonClickEvent(context);
  initApprovalBackButtonClickEvent(context);
  initRevisionModalElementHiddenBsModalEvent(context);
  Object.entries(getApprovalFields(context)).forEach(([field, input]) => {
    for (const eventName of ["input", "change"]) {
      input.addEventListener(eventName, async () => {
        try {
          const validation = revisionDetalleFormValidation.validateVersion(getApprovalFormData(context));
          renderFieldState(input, validation[field]);
          return !validation[field];
        } catch (error) { return context.onError(errors.normalizeClientError(error)); }
      });
    }
  });
  context.dom.revisionObservationInput.addEventListener("input", async () => {
    try {
      const input = context.dom.revisionObservationInput;
      const message = revisionDetalleFormValidation.validateObservation(input.value);
      renderFieldState(input, message);
      return !message;
    } catch (error) { return context.onError(errors.normalizeClientError(error)); }
  });
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.revisionAsignacionComponent = revisionAsignacionComponent.init(context.dom.components.revisionAsignacionComponent, context.dependencies, context.onError);
  if (!context.components.revisionAsignacionComponent)
    return false;
  context.components.revisionPropuestaComponent = revisionPropuestaComponent.init(context.dom.components.revisionPropuestaComponent, context.dependencies, context.onError);
  if (!context.components.revisionPropuestaComponent)
    return false;
  context.components.revisionParticipantesComponent = revisionParticipantesComponent.init(context.dom.components.revisionParticipantesComponent, context.dependencies, context.onError);
  if (!context.components.revisionParticipantesComponent)
    return false;
  context.components.revisionVersionesComponent = revisionVersionesComponent.init(context.dom.components.revisionVersionesComponent, context.dependencies, context.onError);
  if (!context.components.revisionVersionesComponent)
    return false;
  context.components.revisionHistorialComponent = revisionHistorialComponent.init(context.dom.components.revisionHistorialComponent, context.dependencies, context.onError);
  if (!context.components.revisionHistorialComponent)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeReviewModal = (context) => {
  context.state.revisionModal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.revisionModalElement);
  return true;
};

const loadRevisionDetail = async (context) => {
  try {
    if (!Number.isInteger(context.state.asignacionId) || context.state.asignacionId <= 0)
      throw errors.createClientError(new Error("El identificador de la asignación no es válido."));
    const detalle = await context.dependencies.revisionService.getDetailByAsignacion(context.state.asignacionId);
    if (!detalle?.asignacion || !detalle?.propuesta)
      throw errors.createClientError(new Error("No se encontró información para esta asignación."));
    renderDetail(context, detalle);
    showContent(context);
    return { success: true };
  }
  finally {
    renderLoading(context, false);
  }
};

const initializePage = async (context) => {
  initializeReviewModal(context);
  initEvents(context);
  renderLoading(context, true);
  return await loadRevisionDetail(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initRevisionesDetallePageDom(dependencies.root);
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
