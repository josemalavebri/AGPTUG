import showValidationErrors from "../../../components/ui/validationErrors.js";

const form = document.querySelector("#areaForm");
const modalElement = document.querySelector("#areaFormModal");
const modalTitle = document.querySelector("#areaFormModalTitle");
const areaIdInput = document.querySelector("#areaId");
const nombreInput = document.querySelector("#areaNombre");
const saveButton = document.querySelector("#saveAreaButton");

let modal;

const setFieldError = (input, message) => {
  input.classList.toggle("is-invalid", Boolean(message));
  const feedback = input.nextElementSibling;
  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = message ?? "";
  }
};

const clearValidation = () => {
  form?.querySelectorAll(".is-invalid").forEach((input) => {
    input.classList.remove("is-invalid");
  });
  form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
};

const reset = () => {
  form?.reset();
  if (areaIdInput) areaIdInput.value = "";
  clearValidation();
};

const validateName = () => {
  const value = nombreInput.value.trim();
  let message = "";

  if (!value) {
    message = "El nombre del área es obligatorio.";
  } else if (value.length > 150) {
    message = "El nombre no puede superar los 150 caracteres.";
  }

  setFieldError(nombreInput, message);
  return !message;
};

const showServerErrors = (error) =>
  showValidationErrors(form, error, { nombre: nombreInput });

const getFormData = () => ({
  id: Number(areaIdInput.value) || null,
  request: { nombre: nombreInput.value.trim() },
});

const openCreate = () => {
  reset();
  modalTitle.textContent = "Nueva área de conocimiento";
  modal.show();
};

const openEdit = (area) => {
  reset();
  areaIdInput.value = area.id;
  nombreInput.value = area.nombre;
  modalTitle.textContent = "Editar área de conocimiento";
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
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (!validateName()) return;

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
