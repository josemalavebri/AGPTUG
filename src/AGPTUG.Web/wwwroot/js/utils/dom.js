const setText = (element, value, fallback = "") => {
  if (!element) return false;
  element.textContent = value ?? fallback;
  return true;
};

const setTextIn = (container, selector, value, fallback) => {
  return setText(container.querySelector(selector), value, fallback);
};

export { setText, setTextIn };
