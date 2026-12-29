const PRIORITY_MAP = {
  baja: {
    label: "Baja",
    className: "priority-indicator--low",
  },

  media: {
    label: "Media",
    className: "priority-indicator--medium",
  },

  alta: {
    label: "Alta",
    className: "priority-indicator--high",
  },
};

const normalize = (value) => {
  return value?.toLowerCase().trim();
};

const getPriorityConfig = (prioridad) => {
  const key = normalize(prioridad);

  return (
    PRIORITY_MAP[key] ?? {
      label: prioridad ?? "Sin prioridad",
      className: "",
    }
  );
};

const renderPriority = (element, prioridad, showIcon = false) => {
  if (!element) {
    return;
  }

  const config = getPriorityConfig(prioridad);

  element.textContent = "";
  element.className = "priority-indicator";

  if (showIcon) {
    const icon = document.createElement("i");

    icon.className = "bi bi-flag-fill me-1";

    element.appendChild(icon);
  }

  element.appendChild(document.createTextNode(config.label));

  if (config.className) {
    element.classList.add(config.className);
  }
};

export { getPriorityConfig, renderPriority };
