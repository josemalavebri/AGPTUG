// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.usuarioContainer && dom.usuarioTemplate) &&
    Boolean(dom.usuarioTemplate?.content?.firstElementChild);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const setContent = (context, container, selector, value) => {
  const element = container.querySelector(selector);
  if (element) {
    element.textContent = value ?? "";
  }
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderRoles = (context, container, roles = []) => {
  const rolesContainer = container.querySelector(".usuario-roles");
  if (!rolesContainer)
    return;
  rolesContainer.replaceChildren();
  if (!Array.isArray(roles) || roles.length === 0) {
    const emptyRole = context.dependencies.root.createElement("span");
    emptyRole.className = "text-muted small";
    emptyRole.textContent = "Sin roles asignados";
    rolesContainer.appendChild(emptyRole);
    return;
  }
  roles.forEach((role) => {
    const badge = context.dependencies.root.createElement("span");
    badge.className = "badge text-bg-light border";
    badge.textContent = typeof role === "string" ? role : (role?.nombre ?? "");
    rolesContainer.appendChild(badge);
  });
};

const renderEmptyState = (context) => {
  if (!context.dom.emptyStateContainer)
    return;
  context.dom.emptyStateContainer.replaceChildren(context.dependencies.emptyStateUI.createEmptyState({
    icon: "bi-people",
    title: "No se encontraron usuarios",
    description: "No hay usuarios que coincidan con la búsqueda."
  }));
  context.dom.emptyStateContainer.classList.remove("d-none");
};

const renderUsers = (context, users = []) => {
  if (!context.dom.usuarioContainer || !Array.isArray(users))
    return;
  context.dom.usuarioContainer.replaceChildren();
  if (users.length === 0) {
    renderEmptyState(context);
    return;
  }
  context.dom.emptyStateContainer?.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  users.forEach((usuario) => {
    const element = createUsuarioElement(context, usuario);
    if (element) {
      fragment.appendChild(element);
    }
  });
  context.dom.usuarioContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createUsuarioElement = (context, usuario) => {
  if (!context.dom.usuarioTemplate)
    return null;
  const clone = context.dom.usuarioTemplate.content.cloneNode(true);
  const usuarioElement = clone.querySelector(".usuario-item");
  if (!usuarioElement)
    return null;
  usuarioElement.dataset.usuarioId = usuario.id;
  const nombreCompleto = `${usuario.nombres ?? ""} ${usuario.apellidos ?? ""}`.trim();
  setContent(context, clone, ".usuario-name", nombreCompleto);
  setContent(context, clone, ".usuario-id", `ID: ${usuario.id}`);
  setContent(context, clone, ".usuario-email", usuario.correo ?? usuario.correo);
  setContent(context, clone, ".usuario-status", usuario.activo ? "Activo" : "Inactivo");
  renderRoles(context, clone, usuario.roles);
  return clone;
};

const handleUsuarioContainerClick = async (context, onEdit, onDelete, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button || !context.dom.usuarioContainer.contains(button))
      return false;
    const usuarioElement = button.closest(".usuario-item");
    if (!usuarioElement)
      return false;
    const usuarioId = Number(usuarioElement.dataset.usuarioId);
    if (!Number.isInteger(usuarioId) || usuarioId <= 0)
      return false;
    switch (button.dataset.action) {
      case "edit":
        await onEdit?.(usuarioId);
        break;
      case "delete":
        await onDelete?.(usuarioId);
        break;
    }
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context, { onEdit, onDelete } = {}) => {
  if (!context.dom.usuarioContainer)
    return false;
  initUsuarioContainerClickEvent(context, onEdit, onDelete);
  return true;
};

const initUsuarioContainerClickEvent = (context, onEdit, onDelete) => {
  context.dom.usuarioContainer.addEventListener("click", handleUsuarioContainerClick.bind(null, context, onEdit, onDelete));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, renderUsers, initEvent, validateDom };
