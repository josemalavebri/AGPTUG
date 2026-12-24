import showValidationErrors from "../../../components/ui/validationErrors.js";

const form = document.querySelector("#sublineaForm");
const modalElement = document.querySelector("#sublineaFormModal");
const modalTitle = document.querySelector("#sublineaFormModalTitle");
const idInput = document.querySelector("#sublineaId");
const lineaSelect = document.querySelector("#sublineaLineaId");
const nombreInput = document.querySelector("#sublineaNombre");
const descripcionInput = document.querySelector("#sublineaDescripcion");
const saveButton = document.querySelector("#saveSublineaButton");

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
    message = "El nombre de la sublínea es obligatorio.";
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

const validateLinea = () => {
  const lineaId = Number(lineaSelect.value);
  const message =
    Number.isInteger(lineaId) && lineaId > 0
      ? ""
      : "Seleccione una línea de investigación.";
  setFieldError(lineaSelect, message);
  return !message;
};

const showServerErrors = (error) =>
  showValidationErrors(form, error, {
    nombre: nombreInput,
    descripcion: descripcionInput,
    lineaInvestigacionId: lineaSelect,
  });

const reset = () => {
  form.reset();
  idInput.value = "";
  clearValidation();
};

const renderLineas = (lineas, selectedId = "") => {
  lineaSelect.replaceChildren();
  const placeholder = document.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Seleccione una línea";
  lineaSelect.appendChild(placeholder);

  lineas.forEach((linea) => {
    const option = document.createElement("option");
    option.value = linea.id;
    option.textContent = linea.nombre;
    option.selected = Number(selectedId) === Number(linea.id);
    lineaSelect.appendChild(option);
  });
};

const openCreate = (lineas, lineaId = null) => {
  reset();
  renderLineas(lineas, lineaId ?? "");
  modalTitle.textContent = "Nueva sublínea";
  modal.show();
};

const openEdit = (sublinea, lineas) => {
  reset();
  idInput.value = sublinea.id;
  nombreInput.value = sublinea.nombre ?? "";
  descripcionInput.value = sublinea.descripcion ?? "";
  renderLineas(lineas, sublinea.lineaInvestigacionId);
  modalTitle.textContent = "Editar sublínea";
  modal.show();
};

const getFormData = () => ({
  id: Number(idInput.value) || null,
  request: {
    nombre: nombreInput.value.trim(),
    descripcion: descripcionInput.value.trim() || null,
    lineaInvestigacionId: Number(lineaSelect.value),
  },
});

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
  lineaSelect.addEventListener("input", validateLinea);
  lineaSelect.addEventListener("change", validateLinea);
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const isValid = validateName() && validateDescription();
    const hasValidLinea = validateLinea();
    if (!isValid || !hasValidLinea) return;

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
