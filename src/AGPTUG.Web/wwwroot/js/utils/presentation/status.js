const STATUS_MAP = {
  abierto: {
    label: "Abierto",
    className: "badge-success",
  },

  "en-progreso": {
    label: "En proceso",
    className: "badge-warning",
  },

  resuelto: {
    label: "Resuelto",
    className: "badge-secondary",
  },

  cerrado: {
    label: "Cerrado",
    className: "badge-secondary",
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
  element.className = "badge";

  if (config.className) {
    element.classList.add(config.className);
  }
};

export { getStatusConfig, renderStatus };
