const findInput = (form, field, fields) => {
  const name = field.replace(/^\$\./, "").split(/[.\[]/)[0];
  const mapped = fields[name];

  if (mapped) {
    return typeof mapped === "string" ? form.querySelector(mapped) : mapped;
  }

  return Array.from(form.elements).find(
    (element) =>
      element.name?.toLowerCase() === name.toLowerCase() ||
      element.id?.toLowerCase() === name.toLowerCase(),
  );
};

const findFeedback = (input) => {
  const group = input.closest(".input-group");
  const anchor = group ?? input;

  if (anchor.nextElementSibling?.classList.contains("invalid-feedback")) {
    return anchor.nextElementSibling;
  }

  const feedback = document.createElement("div");
  feedback.className = "invalid-feedback";
  anchor.insertAdjacentElement("afterend", feedback);
  return feedback;
};

const showValidationErrors = (form, error, fields = {}) => {
  const validationErrors = error?.validationErrors;
  if (!form || !validationErrors) return false;

  let firstInvalid = null;
  let unmapped = false;

  Object.entries(validationErrors).forEach(([field, messages]) => {
    const input = findInput(form, field, fields);
    if (!input || !Array.isArray(messages)) {
      unmapped = true;
      return;
    }

    const feedback = findFeedback(input);
    feedback.textContent = messages.join(" ");
    input.classList.add("is-invalid");

    const clear = () => {
      input.classList.remove("is-invalid");
      feedback.textContent = "";
    };

    input.addEventListener("input", clear, { once: true });
    input.addEventListener("change", clear, { once: true });
    firstInvalid ??= input;
  });

  firstInvalid?.focus();
  return Boolean(firstInvalid) && !unmapped;
};

export default showValidationErrors;
