import errors from "../../../infrastructure/errors.js";
import { clearFormValidation, renderFieldError as writeFieldError } from "./formControls.js";
import { MESSAGES } from "../../../constants/messages.js";

// ======================================================
// BÚSQUEDA DE ELEMENTOS DEL FORMULARIO
// ======================================================

const findInput = (form, field, fields) => {
  const name = field.replace(/^\$\./, "").split(/[.\[]/)[0];
  const mapped = Object.hasOwn(fields, field) ? fields[field]
    : Object.hasOwn(fields, name) ? fields[name] : null;
  if (mapped) return typeof mapped === "string" ? form.querySelector(mapped) : mapped;

  const inputs = form.elements ?? form.querySelectorAll("input,select,textarea");
  return Array.from(inputs).find((element) =>
    element.name?.toLowerCase() === name.toLowerCase() ||
    element.id?.toLowerCase() === name.toLowerCase(),
  );
};

const findFeedback = (input) => {
  const anchor = input.closest(".input-group") ?? input;
  const groupFeedback = anchor !== input ? anchor.querySelector(".invalid-feedback") : null;
  if (groupFeedback) return groupFeedback;
  const sibling = anchor.nextElementSibling;
  if (sibling?.classList.contains("invalid-feedback")) return sibling;
  if (sibling?.classList.contains("form-text") &&
      sibling.nextElementSibling?.classList.contains("invalid-feedback"))
    return sibling.nextElementSibling;

  const feedback = input.ownerDocument.createElement("div");
  feedback.className = "invalid-feedback";
  if (sibling?.classList.contains("form-text")) {
    sibling.insertAdjacentElement("afterend", feedback);
  } else {
    anchor.insertAdjacentElement("afterend", feedback);
  }
  return feedback;
};

// ======================================================
// RENDERIZADO
// ======================================================

const renderSummary = (form, messages) => {
  const summary = form.ownerDocument.createElement("div");
  summary.setAttribute("data-validation-summary", "");
  summary.setAttribute("role", "alert");
  summary.setAttribute("tabindex", "-1");
  summary.className = "alert alert-danger";
  summary.textContent = messages.join(" ") || MESSAGES.ERROR.VALIDATION;
  const container = form.querySelector(".modal-body") ?? form;
  container.prepend(summary);
  return summary;
};

const renderFieldError = (input, messages) => {
  const feedback = findFeedback(input);
  writeFieldError(input, messages.join(" "), feedback);

  const clear = () => {
    input.classList.remove("is-invalid");
    feedback.textContent = "";
  };
  input.addEventListener("input", clear, { once: true });
  input.addEventListener("change", clear, { once: true });
};

// ======================================================
// PRESENTACIÓN DE LA VALIDACIÓN
// ======================================================

const showValidationErrors = (form, error, fields = {}) => {
  if (!form || !errors.isValidationError(error)) return false;

  clearFormValidation(form, { clearValid: false });
  const fieldErrors = error.validationErrors;
  const entries = fieldErrors && typeof fieldErrors === "object" && !Array.isArray(fieldErrors)
    ? Object.entries(fieldErrors) : [];
  const summaryMessages = [];
  let firstInvalid = null;

  entries.forEach(([field, values]) => {
    const messages = Array.isArray(values)
      ? values.filter((value) => typeof value === "string" && value.trim()) : [];
    const input = findInput(form, field, fields);
    if (!input || messages.length === 0) {
      summaryMessages.push(...(messages.length ? messages : [MESSAGES.ERROR.VALIDATION]));
      return;
    }
    renderFieldError(input, messages);
    firstInvalid ??= input;
  });

  const summary = summaryMessages.length || !firstInvalid
    ? renderSummary(form, summaryMessages) : null;
  const focusTarget = firstInvalid?.classList.contains("multi-select-choices__native")
    ? firstInvalid.previousElementSibling?.querySelector("input") : firstInvalid;
  (focusTarget ?? firstInvalid ?? summary)?.focus();
  return true;
};

export default showValidationErrors;
