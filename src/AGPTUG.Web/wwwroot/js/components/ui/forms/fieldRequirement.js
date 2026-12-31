const updateLabel = (label) => {
  const control = label.control;
  if (!control?.matches("input:not([type=hidden]):not([type=checkbox]):not([type=radio]), select, textarea")) return;

  const existing = label.querySelector(".field-requirement");
  if (label.matches("[data-hide-requirement]") ||
      label.closest('[data-page="authPage"], [data-requirement-group]') ||
      control.matches("input[type=search]") ||
      /search|buscar|filter|filtro/i.test(control.id) ||
      /^\s*buscar\b/i.test(label.textContent)) {
    existing?.remove();
    return;
  }
  const hasOptionalText = /\(opcional\)/i.test(label.textContent.replace(existing?.textContent ?? "", ""));
  const required = control.required;

  if (!required && hasOptionalText) {
    existing?.remove();
    return;
  }

  const indicator = existing ?? document.createElement("span");
  const className = `field-requirement ${required ? "field-requirement--required" : "field-requirement--optional"}`;
  const text = required ? " (obligatorio)" : " (opcional)";
  if (indicator.className !== className) indicator.className = className;
  if (indicator.textContent !== text) indicator.textContent = text;
  if (!existing) label.append(indicator);
};

const updateLabels = (root = document) => {
  root.querySelectorAll("label[for]").forEach(updateLabel);
};

const init = () => {
  updateLabels();
  const observer = new MutationObserver((mutations) => {
    for (const mutation of mutations) {
      if (mutation.type === "attributes") {
        mutation.target.labels?.forEach(updateLabel);
      } else if (mutation.addedNodes.length) {
        for (const node of mutation.addedNodes) {
          if (node.nodeType !== Node.ELEMENT_NODE || node.classList.contains("field-requirement")) continue;
          if (node.matches("form, label, input, select, textarea") || node.querySelector("form, label, input, select, textarea")) {
            updateLabels();
            break;
          }
        }
      }
    }
  });
  observer.observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ["required"] });
};

export default { init };
