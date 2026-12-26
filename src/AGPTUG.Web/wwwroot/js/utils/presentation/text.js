const HTML_ENTITIES = {
  "&": "&amp;",
  "<": "&lt;",
  ">": "&gt;",
  '"': "&quot;",
  "'": "&#39;",
};

const escapeHtml = (value) => {
  return String(value ?? "").replace(/[&<>"']/g, (character) => HTML_ENTITIES[character]);
};

const normalizeSearchText = (value, { ignoreAccents = false } = {}) => {
  const text = String(value ?? "").trim().toLowerCase();
  return ignoreAccents ? text.normalize("NFD").replace(/[\u0300-\u036f]/g, "") : text;
};

export { escapeHtml, normalizeSearchText };
