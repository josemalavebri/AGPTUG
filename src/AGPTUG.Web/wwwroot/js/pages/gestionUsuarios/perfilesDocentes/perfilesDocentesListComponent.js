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
  return Boolean(dom && dom.perfilDocenteContainer && dom.perfilDocenteTemplate) &&
    Boolean(dom.perfilDocenteTemplate?.content?.firstElementChild);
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

const renderEmptyState = (context) => {
  if (!context.dom.emptyStateContainer)
    return;
  context.dom.emptyStateContainer.replaceChildren(context.dependencies.emptyStateUI.createEmptyState({
    icon: "bi-person-badge",
    title: "No se encontraron perfiles docentes",
    description: "No hay perfiles que coincidan con la búsqueda."
  }));
  context.dom.emptyStateContainer.classList.remove("d-none");
};

const renderPerfilesDocentes = (context, perfiles = []) => {
  if (!context.dom.perfilDocenteContainer || !Array.isArray(perfiles))
    return;
  context.dom.perfilDocenteContainer.replaceChildren();
  if (perfiles.length === 0) {
    renderEmptyState(context);
    return;
  }
  context.dom.emptyStateContainer?.classList.add("d-none");
  const fragment = context.dependencies.root.createDocumentFragment();
  perfiles.forEach((perfil) => {
    const element = createPerfilDocenteElement(context, perfil);
    if (element) {
      fragment.appendChild(element);
    }
  });
  context.dom.perfilDocenteContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createPerfilDocenteElement = (context, perfil) => {
  if (!context.dom.perfilDocenteTemplate)
    return null;
  const clone = context.dom.perfilDocenteTemplate.content.cloneNode(true);
  const perfilElement = clone.querySelector(".perfil-docente-item");
  if (!perfilElement)
    return null;
  perfilElement.dataset.perfilDocenteId = perfil.id;
  const nombreCompleto = `${perfil.nombres ?? ""} ${perfil.apellidos ?? ""}`.trim();
  setContent(context, clone, ".perfil-docente-name", nombreCompleto);
  setContent(context, clone, ".perfil-docente-cedula", perfil.cedula);
  setContent(context, clone, ".perfil-docente-titulo-tercer-nivel", perfil.tituloTercerNivel);
  setContent(context, clone, ".perfil-docente-titulo-cuarto-nivel", perfil.tituloCuartoNivel || "No registrado");
  setContent(context, clone, ".perfil-docente-tipo", perfil.tipoTrabajoTitulacion);
  return clone;
};

const handlePerfilDocenteContainerClick = async (context, onEdit, onDelete, event) => {
  try {
    const button = event.target.closest("[data-action]");
    if (!button || !context.dom.perfilDocenteContainer.contains(button))
      return false;
    const perfilElement = button.closest(".perfil-docente-item");
    if (!perfilElement)
      return false;
    const perfilId = Number(perfilElement.dataset.perfilDocenteId);
    if (!Number.isInteger(perfilId) || perfilId <= 0)
      return false;
    switch (button.dataset.action) {
      case "edit":
        await onEdit?.(perfilId);
        break;
      case "delete":
        await onDelete?.(perfilId);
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
  if (!context.dom.perfilDocenteContainer)
    return false;
  initPerfilDocenteContainerClickEvent(context, onEdit, onDelete);
  return true;
};

const initPerfilDocenteContainerClickEvent = (context, onEdit, onDelete) => {
  context.dom.perfilDocenteContainer.addEventListener("click", handlePerfilDocenteContainerClick.bind(null, context, onEdit, onDelete));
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

export default { init, renderPerfilesDocentes, initEvent, validateDom };
