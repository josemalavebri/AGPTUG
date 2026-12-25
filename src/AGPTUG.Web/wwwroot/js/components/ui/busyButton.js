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

export { renderBusyButton, renderBusyButtonHtml };
