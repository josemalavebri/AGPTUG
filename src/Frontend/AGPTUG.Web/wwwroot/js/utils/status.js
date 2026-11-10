const STATUS_MAP = {
  abierto: {
    label: "Abierto",
    className: "status-open",
  },

  "en-progreso": {
    label: "En proceso",
    className: "status-progress",
  },

  resuelto: {
    label: "Resuelto",
    className: "status-closed",
  },

  cerrado: {
    label: "Cerrado",
    className: "status-closed",
  },
};

const normalize = (value) => {
  return value?.toLowerCase().trim();
};

const getStatusConfig = (estado) => {
  const key = normalize(estado);

  return (
    STATUS_MAP[key] ?? {
      label: estado ?? "Sin estado",
      className: "",
    }
  );
};

const renderStatus = (element, estado) => {
  if (!element) {
    return;
  }

  const config = getStatusConfig(estado);

  element.textContent = config.label;
  element.className = "status";

  if (config.className) {
    element.classList.add(config.className);
  }
};

export { getStatusConfig, renderStatus };
