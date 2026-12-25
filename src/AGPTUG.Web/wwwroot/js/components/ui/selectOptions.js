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

export { createOption, renderOptions, getSelectedNumericValues };
