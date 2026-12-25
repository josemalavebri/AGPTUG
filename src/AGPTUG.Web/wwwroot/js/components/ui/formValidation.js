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

export { renderFieldError, renderFieldValidation, validateField, clearFormValidation };
