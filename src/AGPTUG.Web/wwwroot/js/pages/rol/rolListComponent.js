import emptyStateUI from "../../components/ui/emptyState.js";

const rolContainer = document.querySelector("#rolContainer");
const rolTemplate = document.querySelector("#rolTemplate");
const emptyStateContainer = document.querySelector("#emptyState");

const setContent = (container, selector, value) => {
  const element = container.querySelector(selector);

  if (element) {
    element.textContent = value ?? "";
  }
};

const createRolElement = (rol) => {
  if (!rolTemplate) return null;

  const clone = rolTemplate.content.cloneNode(true);
  const rolElement = clone.querySelector(".rol-item");

  if (rolElement) {
    rolElement.dataset.rolId = rol.id;
  }

  setContent(clone, ".rol-name", rol.nombre);
  setContent(clone, ".rol-id", `ID: ${rol.id}`);

  return clone;
};

const renderEmptyState = () => {
  if (!emptyStateContainer) return;

  emptyStateContainer.replaceChildren(
    emptyStateUI.createEmptyState({
      icon: "bi-shield-lock",
      title: "No se encontraron roles",
      description: "No hay roles que coincidan con la búsqueda.",
    }),
  );

  emptyStateContainer.classList.remove("d-none");
};

const renderRoles = (roles = []) => {
  if (!rolContainer || !Array.isArray(roles)) return;

  rolContainer.replaceChildren();

  if (roles.length === 0) {
    renderEmptyState();
    return;
  }

  emptyStateContainer?.classList.add("d-none");

  const fragment = document.createDocumentFragment();

  roles.forEach((rol) => {
    const element = createRolElement(rol);

    if (element) {
      fragment.appendChild(element);
    }
  });

  rolContainer.appendChild(fragment);
};

const initEvents = ({ onEdit, onDelete }) => {
  rolContainer?.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action]");

    if (!button || !rolContainer.contains(button)) return;

    const rolElement = button.closest(".rol-item");
    const rolId = Number(rolElement?.dataset.rolId);

    if (!rolId) return;

    switch (button.dataset.action) {
      case "edit":
        onEdit?.(rolId);
        break;

      case "delete":
        onDelete?.(rolId);
        break;
    }
  });
};

export default { renderRoles, initEvents };
