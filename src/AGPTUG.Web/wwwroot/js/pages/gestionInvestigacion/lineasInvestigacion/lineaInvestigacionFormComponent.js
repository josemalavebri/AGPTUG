import showValidationErrors from "../../../components/ui/validationErrors.js";

const form = document.querySelector("#lineaForm");
const modalElement = document.querySelector("#lineaFormModal");
const modalTitle = document.querySelector("#lineaFormModalTitle");
const idInput = document.querySelector("#lineaId");
const nombreInput = document.querySelector("#lineaNombre");
const descripcionInput = document.querySelector("#lineaDescripcion");
const saveButton = document.querySelector("#saveLineaButton");

let modal;

const clearValidation = () => {
  form?.querySelectorAll(".is-invalid").forEach((input) => {
    input.classList.remove("is-invalid");
  });
  form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
};

const setFieldError = (input, message) => {
  input.classList.toggle("is-invalid", Boolean(message));
  const feedback = input.nextElementSibling;
  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = message ?? "";
  }
};

const validateName = () => {
  const value = nombreInput.value.trim();
  let message = "";

  if (!value) {
    message = "El nombre de la línea es obligatorio.";
  } else if (value.length > 150) {
    message = "El nombre no puede superar los 150 caracteres.";
  }

  setFieldError(nombreInput, message);
  return !message;
};

const validateDescription = () => {
  const message =
    descripcionInput.value.length > 500
      ? "La descripción no puede superar los 500 caracteres."
      : "";
  setFieldError(descripcionInput, message);
  return !message;
};

const showServerErrors = (error) =>
  showValidationErrors(form, error, {
    nombre: nombreInput,
    descripcion: descripcionInput,
  });

const reset = () => {
  form.reset();
  idInput.value = "";
  clearValidation();
};

const getFormData = () => ({
  id: Number(idInput.value) || null,
  request: {
    nombre: nombreInput.value.trim(),
    descripcion: descripcionInput.value.trim() || null,
  },
});

const openCreate = () => {
  reset();
  modalTitle.textContent = "Nueva línea";
  modal.show();
};

const openEdit = (linea) => {
  reset();
  idInput.value = linea.id;
  nombreInput.value = linea.nombre ?? "";
  descripcionInput.value = linea.descripcion ?? "";
  modalTitle.textContent = "Editar línea";
  modal.show();
};

const close = () => modal.hide();

const setLoading = (loading) => {
  saveButton.disabled = loading;
  saveButton.textContent = loading ? "Guardando..." : "Guardar";
};

const init = (onSubmit) => {
  if (!form) return;

  if (!window.bootstrap?.Modal) {
    throw new Error("Bootstrap Modal no está disponible.");
  }

  modal = window.bootstrap.Modal.getOrCreateInstance(modalElement);
  nombreInput.addEventListener("input", validateName);
  nombreInput.addEventListener("change", validateName);
  descripcionInput.addEventListener("input", validateDescription);
  descripcionInput.addEventListener("change", validateDescription);
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (!validateName() || !validateDescription()) return;

    await onSubmit?.(getFormData());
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
