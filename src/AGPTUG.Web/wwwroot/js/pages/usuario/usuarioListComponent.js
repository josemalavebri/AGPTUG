// Archivo: usuarioListComponent.js

import emptyStateUI from "../../components/ui/emptyState.js";

const usuarioContainer = document.querySelector("#usuarioContainer");
const usuarioTemplate = document.querySelector("#usuarioTemplate");
const emptyStateContainer = document.querySelector("#emptyState");

const setContent = (container, selector, value) => {
  const element = container.querySelector(selector);

  if (element) {
    element.textContent = value ?? "";
  }
};

const renderRoles = (container, roles = []) => {
  const rolesContainer = container.querySelector(".usuario-roles");

  if (!rolesContainer) return;

  rolesContainer.replaceChildren();

  const activeRoles = roles.filter((role) => role.activo);

  if (!activeRoles.length) {
    const emptyRole = document.createElement("span");

    emptyRole.className = "text-muted small";
    emptyRole.textContent = "Sin roles asignados";

    rolesContainer.appendChild(emptyRole);
    return;
  }

  activeRoles.forEach((role) => {
    const badge = document.createElement("span");

    badge.className = "badge text-bg-light border";
    badge.textContent = role.nombre;

    rolesContainer.appendChild(badge);
  });
};

const createUsuarioElement = (usuario) => {
  if (!usuarioTemplate) return null;

  const clone = usuarioTemplate.content.cloneNode(true);
  const usuarioElement = clone.querySelector(".usuario-item");

  if (usuarioElement) {
    usuarioElement.dataset.usuarioId = usuario.id;
  }

  const nombreCompleto = `${usuario.nombres} ${usuario.apellidos}`;

  setContent(clone, ".usuario-name", nombreCompleto);
  setContent(clone, ".usuario-id", `ID: ${usuario.id}`);
  setContent(clone, ".usuario-email", usuario.correo);

  setContent(clone, ".usuario-status", usuario.activo ? "Activo" : "Inactivo");

  renderRoles(clone, usuario.roles);

  return clone;
};

const renderEmptyState = () => {
  if (!emptyStateContainer) return;

  emptyStateContainer.replaceChildren(
    emptyStateUI.createEmptyState({
      icon: "bi-people",
      title: "No se encontraron usuarios",
      description: "No hay usuarios que coincidan con la búsqueda.",
    }),
  );

  emptyStateContainer.classList.remove("d-none");
};

const renderUsers = (users = []) => {
  if (!usuarioContainer || !Array.isArray(users)) return;

  usuarioContainer.replaceChildren();

  if (users.length === 0) {
    renderEmptyState();
    return;
  }

  emptyStateContainer?.classList.add("d-none");

  const fragment = document.createDocumentFragment();

  users.forEach((usuario) => {
    const element = createUsuarioElement(usuario);

    if (element) {
      fragment.appendChild(element);
    }
  });

  usuarioContainer.appendChild(fragment);
};

const initEvents = ({ onEdit, onDelete }) => {
  usuarioContainer?.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action]");

    if (!button || !usuarioContainer.contains(button)) return;

    const usuarioElement = button.closest(".usuario-item");
    const usuarioId = Number(usuarioElement?.dataset.usuarioId);

    if (!usuarioId) return;

    switch (button.dataset.action) {
      case "edit":
        onEdit?.(usuarioId);
        break;

      case "delete":
        onDelete?.(usuarioId);
        break;
    }
  });
};

export default {
  renderUsers,
  initEvents,
};
