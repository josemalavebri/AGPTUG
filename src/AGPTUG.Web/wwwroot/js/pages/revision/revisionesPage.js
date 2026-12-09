import revisionService from "../../services/revisionService.js";
import alertUI from "../../components/ui/alert.js";

import revisionFilter from "./revisionFilterComponent.js";
import revisionList from "./revisionListComponent.js";

import { MESSAGES } from "../../constants/messages.js";

const revisionTableBody = document.querySelector("#revisionTableBody");

const revisionModalElement = document.querySelector("#revisionStateModal");
const observationInput = document.querySelector("#revisionObservation");
const observationError = document.querySelector("#observationError");
const characterCount = document.querySelector("#observationCharacterCount");
const confirmButton = document.querySelector("#confirmRevisionState");
const modalTitle = document.querySelector("#revisionStateModalLabel");
const modalDescription = document.querySelector("#revisionStateDescription");

const modal = bootstrap.Modal.getOrCreateInstance(revisionModalElement);

let revisiones = [];
let revisionSeleccionada = null;

const estadosRevision = {
  1: {
    nombre: "Pendiente",
    titulo: "Registrar revisión pendiente",
    descripcion: "Registra la observación correspondiente a esta revisión.",
    boton: "btn-secondary",
  },
  3: {
    nombre: "Cambio de revisor",
    titulo: "Solicitar cambio de revisor",
    descripcion: "Indica por qué solicitas que se te reasigne esta propuesta.",
    boton: "btn-warning",
  },
  5: {
    nombre: "Aprobado",
    titulo: "Aprobar propuesta",
    descripcion: "Registra la observación correspondiente a la aprobación.",
    boton: "btn-success",
  },
  6: {
    nombre: "Rechazado",
    titulo: "Rechazar propuesta",
    descripcion: "Indica los motivos del rechazo de la propuesta.",
    boton: "btn-danger",
  },
};

const renderRevisions = () => {
  const revisionesFiltradas = revisionFilter.filterRevisions(revisiones);
  revisionList.render(revisionesFiltradas);
};

const openStateModal = (revision, estadoRevisionId) => {
  const estado = estadosRevision[estadoRevisionId];

  if (!estado) return;

  revisionSeleccionada = {
    asignacionId: revision.asignacionId,
    versionPropuestaId: revision.versionPropuestaId,
    estadoRevisionId,
  };

  modalTitle.textContent = estado.titulo;
  modalDescription.textContent = estado.descripcion;

  observationInput.value = "";
  observationError.classList.add("d-none");
  characterCount.textContent = "0 / 1000";

  confirmButton.className = `btn ${estado.boton}`;
  confirmButton.textContent = "Confirmar";
  confirmButton.disabled = false;

  modal.show();
};

const clearModal = () => {
  revisionSeleccionada = null;
  observationInput.value = "";
  observationError.classList.add("d-none");
  characterCount.textContent = "0 / 1000";

  confirmButton.disabled = false;
  confirmButton.textContent = "Confirmar";
};

const registerRevision = async () => {
  if (!revisionSeleccionada) return;

  const observacion = observationInput.value.trim();

  if (!observacion) {
    observationError.textContent = "La observación es obligatoria.";
    observationError.classList.remove("d-none");
    observationInput.focus();
    return;
  }

  const { asignacionId, versionPropuestaId, estadoRevisionId } =
    revisionSeleccionada;

  const request = {
    versionPropuestaId,
    estadoRevisionId,
    observacion,
  };

  try {
    confirmButton.disabled = true;
    confirmButton.innerHTML = `
      <span class="spinner-border spinner-border-sm me-1" aria-hidden="true"></span>
      Guardando...
    `;

    if (estadoRevisionId === 3) {
      await revisionService.requestReviewerChange(asignacionId, request);
    } else {
      await revisionService.create(asignacionId, request);
    }

    modal.hide();
    await loadRevisiones();

    await alertUI.success("La revisión se registró correctamente.");
  } catch (error) {
    console.error("Error al registrar la revisión:", error);

    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  } finally {
    confirmButton.disabled = false;
    confirmButton.textContent = "Confirmar";
  }
};

const initEvents = () => {
  revisionFilter.initEvents(renderRevisions);

  revisionTableBody.addEventListener("click", (event) => {
    const button = event.target.closest('[data-action="update-state"]');

    if (!button) return;

    const row = button.closest("[data-revision-id]");
    const revisionId = Number(row?.dataset.revisionId);
    const estadoRevisionId = Number(button.dataset.stateId);

    if (!revisionId || !estadosRevision[estadoRevisionId]) return;

    const revision = revisiones.find((item) => item.id === revisionId);

    if (!revision) return;

    openStateModal(revision, estadoRevisionId);
  });

  observationInput.addEventListener("input", () => {
    const length = observationInput.value.length;

    characterCount.textContent = `${length} / 1000`;

    if (observationInput.value.trim()) {
      observationError.classList.add("d-none");
    }
  });

  confirmButton.addEventListener("click", registerRevision);

  revisionModalElement.addEventListener("hidden.bs.modal", clearModal);
};

const loadRevisiones = async () => {
  try {
    const response = await revisionService.getAll();

    if (!Array.isArray(response)) {
      throw new Error(
        "La respuesta de revisiones no tiene el formato esperado.",
      );
    }

    revisiones = response;
    renderRevisions();
  } catch (error) {
    console.error("Error al cargar las revisiones:", error);

    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const init = async () => {
  initEvents();
  await loadRevisiones();
};

init();
