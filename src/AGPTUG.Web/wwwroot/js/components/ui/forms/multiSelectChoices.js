const enhance = (select) => {
  const root = select.ownerDocument;
  const label = root.querySelector(`label[for="${select.id}"]`);
  const panel = root.createElement("div");
  panel.className = "multi-select-choices";
  panel.setAttribute("role", "group");
  panel.setAttribute("aria-label", label?.textContent.trim() || "Opciones");
  const summary = root.createElement("div");
  summary.className = "multi-select-choices__summary px-3 py-2";
  const list = root.createElement("div");
  list.className = "multi-select-choices__list overflow-y-auto p-1 gap-1";
  panel.append(summary, list);
  select.before(panel);
  select.classList.add("multi-select-choices__native");
  select.tabIndex = -1;
  select.setAttribute("aria-hidden", "true");
  select.required = false;
  label?.addEventListener("click", (event) => {
    event.preventDefault();
    list.querySelector("input")?.focus();
  });

  const sync = () => {
    const options = Array.from(select.options).filter((option) => option.value && !option.disabled);
    list.replaceChildren();
    options.forEach((option) => {
      const item = root.createElement("label");
      item.className = "multi-select-choices__item d-flex align-items-center gap-2 px-2 py-1";
      const checkbox = root.createElement("input");
      checkbox.type = "checkbox";
      checkbox.className = "form-check-input";
      checkbox.checked = option.selected;
      checkbox.disabled = select.disabled;
      const caption = root.createElement("span");
      caption.textContent = option.textContent;
      item.append(checkbox, caption);
      list.appendChild(item);
      checkbox.addEventListener("change", () => {
        option.selected = checkbox.checked;
        select.dispatchEvent(new Event("change", { bubbles: true }));
      });
    });
    const count = options.filter((option) => option.selected).length;
    summary.textContent = count === 0 ? "Selecciona una o varias opciones" : `${count} ${count === 1 ? "opción seleccionada" : "opciones seleccionadas"}`;
    panel.classList.toggle("is-disabled", select.disabled);
  };
  select.addEventListener("change", sync);
  select.form?.addEventListener("reset", () => queueMicrotask(sync));
  new MutationObserver(sync).observe(select, { childList: true, subtree: true, attributes: true, attributeFilter: ["disabled"] });
  sync();
};

const init = (root = document) => {
  root.querySelectorAll("select[multiple]").forEach(enhance);
};

export default { init };
