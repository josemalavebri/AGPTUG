// ======================================================
// IMPORTACIONES
// ======================================================

import { setTextIn } from "../../../utils/interaction/dom.js";
import errors from "../../../infrastructure/errors.js";
import { getRoleName, getRoleClass } from "./usuarioRolStyles.js";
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
    badge.className = `badge usuario-rol ${getRoleClass(role)}`;
    badge.textContent = getRoleName(role);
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
  if (!context.dom.usuarioTemplate) {
    return null;
  }
  const clone = context.dom.usuarioTemplate.content.cloneNode(true);
  const usuarioElement = clone.querySelector(".usuario-item");
  if (!usuarioElement) {
    return null;
  }
  usuarioElement.dataset.usuarioId = usuario.id;
  usuarioElement.dataset.personaId = usuario.personaId;
  usuarioElement.dataset.perfilDocenteId = usuario.perfilDocenteId ?? "";
  const perfilButton = clone.querySelector(".usuario-perfil");
  if (perfilButton)
    perfilButton.disabled = !usuario.perfilDocenteId;
  const perfilDeleteButton = clone.querySelector(".usuario-perfil-delete");
  if (perfilDeleteButton)
    perfilDeleteButton.disabled = !usuario.perfilDocenteId;
  const reactivarButton = clone.querySelector('[data-action="perfil-reactivar"]');
  const perfilInactivo = usuario.tienePerfilDocenteInactivo === true;
  if (reactivarButton) {
    reactivarButton.disabled = !perfilInactivo;
    reactivarButton.classList.toggle("d-none", !perfilInactivo);
  }
  const nombreCompleto = `${usuario.nombres ?? ""} ${usuario.apellidos ?? ""}`.trim();
  setTextIn(clone, ".usuario-id", String(usuario.id));
  setTextIn(clone, ".usuario-cedula", usuario.cedula ?? "—");
  setTextIn(clone, ".usuario-name", nombreCompleto);
  const perfilEstado = clone.querySelector(".usuario-perfil-estado");
  if (perfilEstado) {
    const badge = context.dependencies.root.createElement("span");
    badge.className = usuario.perfilDocenteId
      ? "badge border-0 bg-success-subtle text-success-emphasis"
      : "badge border-0 bg-secondary-subtle text-secondary-emphasis";
    badge.textContent = usuario.perfilDocenteId ? "Sí" : perfilInactivo ? "Inactivo" : "No";
    perfilEstado.replaceChildren(badge);
  }
  setTextIn(clone, ".usuario-correo-personal", usuario.correoPersonal ?? "—");
  setTextIn(clone, ".usuario-status", usuario.activo ? "Activo" : "Inactivo");
  renderRoles(context, clone, usuario.roles);
  return clone;
};

const handleUsuarioContainerClick = async (context, actions, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button || button.disabled || !context.dom.usuarioContainer.contains(button))
      return false;
    const usuarioElement = button.closest(".usuario-item");
    if (!usuarioElement)
      return false;
    const usuarioId = Number(usuarioElement.dataset.usuarioId);
    if (!Number.isInteger(usuarioId) || usuarioId <= 0)
      return false;
    switch (button.dataset.action) {
      case "edit":
        await actions.onEdit?.(usuarioId);
        break;
      case "delete":
        await actions.onDelete?.(usuarioId);
        break;
      case "perfil-edit":
        if (Number(usuarioElement.dataset.perfilDocenteId) > 0)
          await actions.onProfileEdit?.(Number(usuarioElement.dataset.perfilDocenteId));
        break;
      case "perfil-delete":
        if (Number(usuarioElement.dataset.perfilDocenteId) > 0)
          await actions.onProfileDelete?.(Number(usuarioElement.dataset.perfilDocenteId));
        break;
      case "perfil-reactivar":
        await actions.onProfileReactivate?.(Number(usuarioElement.dataset.personaId), button);
        break;
      case "detail":
        await actions.onDetail?.(usuarioId, Number(usuarioElement.dataset.perfilDocenteId));
        break;
    }
    return true;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvent = (context, actions = {}) => {
  if (!context.dom.usuarioContainer)
    return false;
  initUsuarioContainerClickEvent(context, actions);
  return true;
};

const initUsuarioContainerClickEvent = (context, actions) => {
  context.dom.usuarioContainer.addEventListener("click", handleUsuarioContainerClick.bind(null, context, actions));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, actions) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initEvent(context, actions);
  return context;
};

export default { init, renderUsers, validateDom };
