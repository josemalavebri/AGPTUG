import showValidationErrors from "../../../components/ui/validationErrors.js";

const form = document.querySelector("#cicloForm");
const modalElement = document.querySelector("#cicloModal");

const modalTitle = document.querySelector("#cicloModalLabel");
const cicloIdInput = document.querySelector("#cicloId");

const nombreInput = document.querySelector("#nombreInput");
const fechaInicioInput = document.querySelector("#fechaInicioInput");
const fechaFinInput = document.querySelector("#fechaFinInput");
const estadoCicloSelect = document.querySelector("#estadoCicloSelect");

const saveButton = document.querySelector("#saveCicloButton");

let modal = null;

// ======================================================
// MODAL
// ======================================================

const initializeModal = () => {
  if (!modalElement) return;

  if (!window.bootstrap?.Modal) {
    throw new Error("Bootstrap Modal no está disponible.");
  }

  modal = window.bootstrap.Modal.getOrCreateInstance(modalElement);
};

// ======================================================
// ESTADOS
// ======================================================

const renderEstados = (estados = [], selectedId = null) => {
  if (!estadoCicloSelect) return;

  estadoCicloSelect.replaceChildren();

  const defaultOption = document.createElement("option");

  defaultOption.value = "";
  defaultOption.textContent = "Seleccione un estado";
  defaultOption.disabled = true;

  estadoCicloSelect.appendChild(defaultOption);

  estados.forEach((estado) => {
    const option = document.createElement("option");

    option.value = estado.id;
    option.textContent = estado.nombre;
    option.selected = Number(estado.id) === Number(selectedId);

    estadoCicloSelect.appendChild(option);
  });

  if (selectedId === null) {
    estadoCicloSelect.value = "";
  }
};

// ======================================================
// VALIDACIONES
// ======================================================

const validationRules = {
  nombre: {
    input: nombreInput,
    validate: (value) => {
      if (!value) return "El nombre del ciclo es obligatorio.";

      if (value.length > 100) {
        return "El nombre no puede superar los 100 caracteres.";
      }

      return null;
    },
  },

  fechaInicio: {
    input: fechaInicioInput,
    validate: (value) => {
      if (!value) return "La fecha de inicio es obligatoria.";

      return null;
    },
  },

  fechaFin: {
    input: fechaFinInput,
    validate: (value) => {
      if (!value) return "La fecha de finalización es obligatoria.";

      if (fechaInicioInput.value && value <= fechaInicioInput.value) {
        return "La fecha de finalización debe ser posterior a la fecha de inicio.";
      }

      return null;
    },
  },

  estadoCicloId: {
    input: estadoCicloSelect,
    validate: (value) => {
      if (!value) return "Debe seleccionar un estado.";

      const id = Number(value);

      if (!Number.isInteger(id) || id <= 0) {
        return "El estado seleccionado no es válido.";
      }

      return null;
    },
  },
};

// ======================================================
// ESTADOS VISUALES DE VALIDACIÓN
// ======================================================

const setFieldValidation = (input, error) => {
  if (!input) return;

  const feedback = input.nextElementSibling;

  input.classList.remove("is-valid", "is-invalid");

  if (error) {
    input.classList.add("is-invalid");

    if (feedback?.classList.contains("invalid-feedback")) {
      feedback.textContent = error;
    }

    return;
  }

  input.classList.add("is-valid");

  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = "";
  }
};

const validateField = (rule) => {
  if (!rule.input) return false;

  const value = rule.input.value.trim();
  const error = rule.validate(value);

  setFieldValidation(rule.input, error);

  return !error;
};

const validateForm = () => {
  let isValid = true;

  Object.values(validationRules).forEach((rule) => {
    if (!validateField(rule)) {
      isValid = false;
    }
  });

  return isValid;
};

const showServerErrors = (error) =>
  showValidationErrors(form, error, {
    nombre: nombreInput,
    fechaInicio: fechaInicioInput,
    fechaFin: fechaFinInput,
    estadoCicloId: estadoCicloSelect,
  });

// ======================================================
// VALIDACIÓN EN TIEMPO REAL
// ======================================================

const initializeLiveValidation = () => {
  Object.values(validationRules).forEach((rule) => {
    rule.input?.addEventListener("input", () => {
      validateField(rule);

      if (rule.input === fechaInicioInput) {
        validateField(validationRules.fechaFin);
      }
    });

    rule.input?.addEventListener("change", () => {
      validateField(rule);

      if (rule.input === fechaInicioInput) {
        validateField(validationRules.fechaFin);
      }
    });
  });
};

// ======================================================
// FORMULARIO
// ======================================================

const reset = () => {
  form?.reset();

  if (cicloIdInput) cicloIdInput.value = "";

  form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });

  form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
};

const configureCreateMode = () => {
  if (modalTitle) {
    modalTitle.textContent = "Nuevo ciclo académico";
  }
};

const configureEditMode = () => {
  if (modalTitle) {
    modalTitle.textContent = "Editar ciclo académico";
  }
};

const openCreate = (estados = []) => {
  reset();

  configureCreateMode();
  renderEstados(estados);

  modal?.show();
};

const openEdit = (ciclo, estados = []) => {
  reset();

  configureEditMode();

  if (cicloIdInput) cicloIdInput.value = ciclo.id;

  nombreInput.value = ciclo.nombre ?? "";
  fechaInicioInput.value = ciclo.fechaInicio ?? "";
  fechaFinInput.value = ciclo.fechaFin ?? "";

  renderEstados(estados, ciclo.estado?.id);

  modal?.show();
};

const close = () => {
  modal?.hide();
};

// ======================================================
// DATOS DEL FORMULARIO
// ======================================================

const getFormData = () => {
  const id = cicloIdInput?.value ? Number(cicloIdInput.value) : null;

  const request = {
    nombre: nombreInput.value.trim(),
    fechaInicio: fechaInicioInput.value,
    fechaFin: fechaFinInput.value,
    estadoCicloId: Number(estadoCicloSelect.value),
  };

  return { id, request };
};

// ======================================================
// ESTADO DE CARGA
// ======================================================

const setLoading = (loading) => {
  if (!saveButton) return;

  saveButton.disabled = loading;
  saveButton.textContent = loading ? "Guardando..." : "Guardar";
};

// ======================================================
// INICIALIZACIÓN
// ======================================================

const init = (onSubmit) => {
  if (!form) return;

  initializeModal();
  initializeLiveValidation();

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (!validateForm()) return;

    const { id, request } = getFormData();

    await onSubmit?.({ id, request });
  });
};

export default {
  init,
  openCreate,
  openEdit,
  close,
  setLoading,
  showServerErrors,
};
