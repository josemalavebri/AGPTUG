const createEmptyState = ({
  icon = "bi-inbox",
  title,
  description = "",
  className = "empty-state text-center py-5",
}) => {
  const empty = document.createElement("div");
  empty.className = className;

  const iconContainer = document.createElement("div");
  iconContainer.className =
    "empty-state__icon rounded-circle mb-3 d-flex align-items-center justify-content-center";

  const iconElement = document.createElement("i");
  iconElement.className = `bi ${icon}`;

  iconContainer.appendChild(iconElement);
  empty.appendChild(iconContainer);

  if (title) {
    const titleElement = document.createElement("div");
    titleElement.className = "empty-state__title fw-semibold mb-1";
    titleElement.textContent = title;

    empty.appendChild(titleElement);
  }

  if (description) {
    const descriptionElement = document.createElement("small");
    descriptionElement.className = "empty-state__description";
    descriptionElement.textContent = description;

    empty.appendChild(descriptionElement);
  }

  return empty;
};

export default { createEmptyState };
