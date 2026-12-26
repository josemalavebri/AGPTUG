// Opciones de selección
const createOption = (root, value, label) => {
  const option = root.createElement("option");
  option.value = value;
  option.textContent = label;
  return option;
};

const renderOptions = (select, items, { placeholder, selectedIds = [] } = {}) => {
  if (!select) return false;
  const root = select.ownerDocument;
  const options = root.createDocumentFragment();
  if (placeholder) {
    const option = createOption(root, "", placeholder.label);
    option.disabled = placeholder.disabled ?? false;
    option.selected = placeholder.selected ?? false;
    options.appendChild(option);
  }
  for (const { value, label } of items) {
    const option = createOption(root, value, label);
    option.selected = selectedIds.includes(value);
    options.appendChild(option);
  }
  select.replaceChildren(options);
  return true;
};

const getSelectedNumericValues = (select) => {
  return Array.from(select?.selectedOptions ?? [], (option) => Number(option.value));
};

// Estado de los botones de formulario
const renderBusyButton = (button, busy, idleLabel = "Guardar", busyLabel = "Guardando...") => {
  if (!button) return false;
  button.disabled = busy;
  button.textContent = busy ? busyLabel : idleLabel;
  return true;
};

const SAVING_HTML = '<span class="spinner-border spinner-border-sm me-2"></span>Guardando...';

const renderBusyButtonHtml = (button, busy, idleHtml, busyHtml = SAVING_HTML) => {
  if (!button) return false;
  button.disabled = busy;
  button.innerHTML = busy ? busyHtml : idleHtml;
  return true;
};

// Validación visual de campos
const renderFieldError = (input, message, feedback = input?.nextElementSibling) => {
  if (!input) return false;
  input.classList.toggle("is-invalid", Boolean(message));
  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = message ?? "";
  }
  return true;
};

const renderFieldValidation = (input, message) => {
  if (!renderFieldError(input, message)) return false;
  input.classList.toggle("is-valid", !message);
  return true;
};

const validateField = (input, validate) => {
  if (!input) return false;
  const message = validate(input.value.trim());
  renderFieldValidation(input, message);
  return !message;
};

const clearFormValidation = (form, { clearValid = true } = {}) => {
  if (!form) return false;
  form.querySelector("[data-validation-summary]")?.remove();
  form.querySelectorAll(".is-invalid").forEach((input) => input.classList.remove("is-invalid"));
  if (clearValid) {
    form.querySelectorAll(".is-valid").forEach((input) => input.classList.remove("is-valid"));
  }
  form.querySelectorAll(".invalid-feedback").forEach((feedback) => { feedback.textContent = ""; });
  return true;
};

export {
  createOption,
  renderOptions,
  getSelectedNumericValues,
  renderBusyButton,
  renderBusyButtonHtml,
  renderFieldError,
  renderFieldValidation,
  validateField,
  clearFormValidation,
};
