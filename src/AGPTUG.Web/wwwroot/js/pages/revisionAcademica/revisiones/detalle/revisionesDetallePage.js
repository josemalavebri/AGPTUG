import revisionService from "../../../../services/revisionAcademica/revisionService.js";
import sublineasService from "../../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import showValidationErrors from "../../../../components/ui/validationErrors.js";

import revisionAsignacionComponent from "./revisionAsignacionComponent.js";
import revisionPropuestaComponent from "./revisionPropuestaComponent.js";
import revisionParticipantesComponent from "./revisionParticipantesComponent.js";
import revisionVersionesComponent from "./revisionVersionesComponent.js";
import revisionHistorialComponent from "./revisionHistorialComponent.js";

const container = document.querySelector("#detalle-revision");

const loading = document.querySelector("#detalleLoading");
const error = document.querySelector("#detalleError");
const content = document.querySelector("#detalleContent");

const revisionModalElement = document.querySelector("#revisionModal");
const revisionForm = document.querySelector("#revisionForm");

const revisionActionInput = document.querySelector("#revisionAction");
const revisionObservationInput = document.querySelector("#revisionObservacion");

const revisionModalTitle = document.querySelector("#revisionModalTitle");
const revisionModalDescription = document.querySelector(
  "#revisionModalDescription",
);
const revisionModalError = document.querySelector("#revisionModalError");

const approvalVersionStep = document.querySelector("#approvalVersionStep");
const approvalObservationStep = document.querySelector(
  "#approvalObservationStep",
);

const approvalContinueButton = document.querySelector(
  "#approvalContinueButton",
);
const approvalBackButton = document.querySelector("#approvalBackButton");
const revisionSubmitButton = document.querySelector("#revisionSubmitButton");

const approvalSummary = document.querySelector("#approvalSummary");
const approvalSummaryTitle = document.querySelector("#approvalSummaryTitle");

const approvalFields = {
  sublineaInvestigacion: document.querySelector("#approvalSublinea"),
  titulo: document.querySelector("#approvalTitulo"),
  objetivoGeneral: document.querySelector("#approvalObjetivoGeneral"),
  objetivosEspecificos: document.querySelector("#approvalObjetivosEspecificos"),
  alcance: document.querySelector("#approvalAlcance"),
};

const approvalDocumentName = document.querySelector("#approvalDocumentoActual");

const approvalDownloadButton = document.querySelector(
  "#approvalDownloadButton",
);

let revisionModal = null;
let selectedReview = null;

const reviewOptions = {
  Cambio: {
    label: "Solicitar cambio de Revisor",
    badgeClass: "bg-warning text-dark",
  },
  "Pendiente-Estudiante": {
    label: "Pendiente del estudiante",
    badgeClass: "bg-info text-dark",
  },
  Aprobado: {
    label: "Aprobado",
    badgeClass: "bg-success",
  },
  Rechazado: {
    label: "Rechazado",
    badgeClass: "bg-danger",
  },
};

const showLoading = () => {
  loading?.classList.remove("d-none");
  error?.classList.add("d-none");
  content?.classList.add("d-none");
};

const showError = (message) => {
  loading?.classList.add("d-none");
  content?.classList.add("d-none");

  if (error) {
    error.textContent = message;
    error.classList.remove("d-none");
  }
};

const showContent = () => {
  loading?.classList.add("d-none");
  error?.classList.add("d-none");
  content?.classList.remove("d-none");
};

const getLatestReviewState = (historial = []) => {
  if (!historial.length) return "Pendiente";

  const latest = historial
    .slice()
    .sort(
      (a, b) =>
        new Date(b.fechaRevision).getTime() -
        new Date(a.fechaRevision).getTime(),
    )[0];

  return latest.estadoRevision || "Pendiente";
};

const renderDetail = (detalle) => {
  revisionAsignacionComponent.render(detalle.asignacion);

  revisionPropuestaComponent.render(detalle.propuesta);

  revisionParticipantesComponent.render(detalle.propuesta.participantes);

  const estadoRevision = getLatestReviewState(detalle.historial);

  revisionVersionesComponent.render(
    detalle.versiones,
    estadoRevision,
    openReviewModal,
  );

  revisionHistorialComponent.render(detalle.historial);
};

const showModalError = (message) => {
  revisionModalError.textContent = message;
  revisionModalError.classList.remove("d-none");
};

const clearModalError = () => {
  revisionModalError.textContent = "";
  revisionModalError.classList.add("d-none");
};

const setSectionDisabled = (section, disabled) => {
  section.querySelectorAll("input, select, textarea").forEach((field) => {
    field.disabled = disabled;
  });
};

const showApprovalVersionStep = () => {
  approvalVersionStep.classList.remove("d-none");
  approvalObservationStep.classList.add("d-none");

  setSectionDisabled(approvalVersionStep, false);
  setSectionDisabled(approvalObservationStep, true);

  approvalContinueButton.classList.remove("d-none");
  approvalBackButton.classList.add("d-none");
  revisionSubmitButton.classList.add("d-none");

  revisionModalTitle.textContent = "Preparar versión definitiva";

  revisionModalDescription.textContent =
    "Completa los datos que tendrá la versión 2 de la propuesta.";
};

const showApprovalObservationStep = () => {
  approvalVersionStep.classList.add("d-none");
  approvalObservationStep.classList.remove("d-none");

  setSectionDisabled(approvalVersionStep, true);
  setSectionDisabled(approvalObservationStep, false);

  approvalContinueButton.classList.add("d-none");
  approvalBackButton.classList.remove("d-none");
  revisionSubmitButton.classList.remove("d-none");

  revisionModalTitle.textContent = "Confirmar aprobación";

  revisionModalDescription.textContent =
    "Registra la observación que acompañará la aprobación de la propuesta.";

  revisionObservationInput.focus();
};

const showObservationOnly = () => {
  approvalVersionStep.classList.add("d-none");
  approvalObservationStep.classList.remove("d-none");

  setSectionDisabled(approvalVersionStep, true);
  setSectionDisabled(approvalObservationStep, false);

  approvalContinueButton.classList.add("d-none");
  approvalBackButton.classList.add("d-none");
  revisionSubmitButton.classList.remove("d-none");

  revisionModalTitle.textContent = reviewOptions[selectedReview.action].label;

  revisionModalDescription.textContent = `Registra la observación correspondiente a la versión ${selectedReview.numeroVersion}.`;
};

const populateApprovalForm = async (version) => {
  const sublineas = await sublineasService.getAll();
  approvalFields.sublineaInvestigacion.replaceChildren();

  const placeholder = document.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Seleccione una sublínea";
  approvalFields.sublineaInvestigacion.appendChild(placeholder);

  sublineas.forEach((sublinea) => {
    const option = document.createElement("option");
    option.value = sublinea.id;
    option.textContent = sublinea.nombre;
    approvalFields.sublineaInvestigacion.appendChild(option);
  });

  approvalFields.sublineaInvestigacion.value = String(
    version.sublineaInvestigacionId ?? "",
  );

  approvalFields.titulo.value = version.titulo || "";

  approvalFields.objetivoGeneral.value = version.objetivoGeneral || "";

  approvalFields.objetivosEspecificos.value =
    version.objetivosEspecificos || "";

  approvalFields.alcance.value = version.alcance || "";

  const hasDocument = Boolean(version.documento);

  approvalDocumentName.textContent =
    version.documento || "No hay documento adjunto";

  approvalDownloadButton.disabled = !hasDocument;
};

const getApprovalFormData = () => ({
  sublineaInvestigacionId: Number(
    approvalFields.sublineaInvestigacion.value,
  ),
  titulo: approvalFields.titulo.value.trim(),
  objetivoGeneral: approvalFields.objetivoGeneral.value.trim(),
  objetivosEspecificos: approvalFields.objetivosEspecificos.value.trim(),
  alcance: approvalFields.alcance.value.trim(),
  documento: selectedReview.version.documento || null,
});

const validateApprovalForm = () => {
  const requiredFields = approvalVersionStep.querySelectorAll("[required]");

  for (const field of requiredFields) {
    if (!field.value.trim()) {
      field.focus();
      field.reportValidity();
      return false;
    }
  }

  return true;
};

const handleApprovalContinue = () => {
  clearModalError();

  if (!validateApprovalForm()) return;

  selectedReview.versionData = getApprovalFormData();

  approvalSummaryTitle.textContent = selectedReview.versionData.titulo;

  approvalSummary.classList.remove("d-none");

  showApprovalObservationStep();
};

const handleApprovalBack = () => {
  clearModalError();
  showApprovalVersionStep();
};

const openReviewModal = (review) => {
  if (!revisionModal) return;

  const option = reviewOptions[review.action];

  if (!option) return;

  selectedReview = { ...review };

  revisionForm.reset();

  clearModalError();

  approvalSummary.classList.add("d-none");
  approvalSummaryTitle.textContent = "";

  revisionActionInput.value = review.action;
  revisionObservationInput.value = "";

  if (review.action === "Aprobado") {
    showApprovalVersionStep();
    approvalContinueButton.disabled = true;
    populateApprovalForm(review.version)
      .catch((loadError) => {
        showModalError(
          loadError.userMessage ?? "No se pudo cargar la lista de sublíneas.",
        );
      })
      .finally(() => {
        approvalContinueButton.disabled = false;
      });
  } else {
    showObservationOnly();
  }

  revisionModal.show();
};

const appendLocalHistory = (action, observation) => {
  const historyContainer = document.querySelector("#historialContainer");

  if (!historyContainer) return;

  const option = reviewOptions[action];

  if (!option) return;

  const card = document.createElement("div");
  card.className = "border rounded-3 p-3 mb-3";

  const header = document.createElement("div");
  header.className =
    "d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2";

  const title = document.createElement("span");
  title.className = "fw-semibold";
  title.textContent = option.label;

  const badge = document.createElement("span");
  badge.className = `badge ${option.badgeClass}`;
  badge.textContent = action;

  header.append(title, badge);

  const date = document.createElement("div");
  date.className = "small text-muted mb-2";

  date.textContent = new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date());

  const observationTitle = document.createElement("div");
  observationTitle.className = "small fw-semibold mb-1";
  observationTitle.textContent = "Observación";

  const observationText = document.createElement("p");
  observationText.className = "mb-0 text-break";
  observationText.textContent = observation;

  card.append(header, date, observationTitle, observationText);

  const emptyMessage = historyContainer.querySelector(".text-muted.small");

  if (emptyMessage && historyContainer.children.length === 1) {
    emptyMessage.remove();
  }

  historyContainer.prepend(card);
};

const handleReviewSubmit = async (event) => {
  event.preventDefault();

  const observation = revisionObservationInput.value.trim();
  const action = revisionActionInput.value;

  if (!selectedReview || !reviewOptions[action]) return;

  clearModalError();

  if (!observation) {
    showModalError("Debes ingresar una observación antes de continuar.");

    revisionObservationInput.focus();

    return;
  }

  if (action === "Aprobado" && !selectedReview.versionData) {
    showModalError("Primero debes completar el formulario de la versión 2.");

    return;
  }

  if (action === "Aprobado") {
    await handleApprovalSubmit(observation);
    return;
  }

  appendLocalHistory(action, observation);

  revisionVersionesComponent.completeReview(action);

  revisionModal.hide();
};

const handleApprovalSubmit = async (observation) => {
  revisionSubmitButton.disabled = true;

  try {
    if (!selectedReview.versionPropuestaId) {
      const version = await revisionService.createVersion(
        selectedReview.propuestaId,
        selectedReview.versionData,
      );
      selectedReview.versionPropuestaId = version.id;
    }

    await revisionService.create(selectedReview.asignacionId, {
      versionPropuestaId: selectedReview.versionPropuestaId,
      estadoRevisionId: selectedReview.estadoRevisionId,
      observacion,
    });

    appendLocalHistory("Aprobado", observation);
    revisionVersionesComponent.completeReview("Aprobado");
    revisionModal.hide();
  } catch (error) {
    if (!showServerErrors(error)) {
      showModalError(error.userMessage ?? "No se pudo registrar la aprobación.");
    }
  } finally {
    revisionSubmitButton.disabled = false;
  }
};

const showServerErrors = (validationErrors) =>
  showValidationErrors(revisionForm, validationErrors, {
    sublineaInvestigacionId: approvalFields.sublineaInvestigacion,
    titulo: approvalFields.titulo,
    objetivoGeneral: approvalFields.objetivoGeneral,
    objetivosEspecificos: approvalFields.objetivosEspecificos,
    alcance: approvalFields.alcance,
    observacion: revisionObservationInput,
  });

const resetReviewModal = () => {
  revisionForm.reset();

  selectedReview = null;

  approvalVersionStep.classList.add("d-none");
  approvalObservationStep.classList.add("d-none");

  setSectionDisabled(approvalVersionStep, false);
  setSectionDisabled(approvalObservationStep, false);

  approvalContinueButton.classList.add("d-none");
  approvalBackButton.classList.add("d-none");
  revisionSubmitButton.classList.remove("d-none");

  approvalSummary.classList.add("d-none");

  clearModalError();
};

const init = async () => {
  const asignacionId = Number(container?.dataset.asignacionId);

  if (!Number.isInteger(asignacionId) || asignacionId <= 0) {
    showError("El identificador de la asignación no es válido.");
    return;
  }

  if (revisionModalElement && window.bootstrap?.Modal) {
    revisionModal =
      window.bootstrap.Modal.getOrCreateInstance(revisionModalElement);
  }

  revisionForm?.addEventListener("submit", handleReviewSubmit);

  approvalContinueButton?.addEventListener("click", handleApprovalContinue);

  approvalBackButton?.addEventListener("click", handleApprovalBack);

  revisionModalElement?.addEventListener("hidden.bs.modal", resetReviewModal);

  showLoading();

  try {
    const detalle = await revisionService.getDetailByAsignacion(asignacionId);

    if (!detalle?.asignacion || !detalle?.propuesta) {
      showError("No se encontró información para esta asignación.");
      return;
    }

    renderDetail(detalle);

    showContent();
  } catch (exception) {
    console.error("Error al cargar el detalle de revisión:", exception);

    showError("No fue posible cargar la información de la revisión.");
  }
};

export default { init };
