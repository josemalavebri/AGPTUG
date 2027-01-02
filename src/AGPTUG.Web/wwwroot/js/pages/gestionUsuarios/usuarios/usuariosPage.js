// ======================================================
// IMPORTACIONES
// ======================================================

import usuarioFilter from "./usuariosFilterComponent.js";
import usuarioList from "./usuariosListComponent.js";
import usuarioDetalle from "./usuarioDetalleComponent.js";
import paginationComponent from "../../../components/data/pagination.js";
import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import debounce from "../../../utils/interaction/debounce.js";
import emptyStateUI from "../../../components/ui/feedback/emptyState.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./usuariosDom.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const getDependencies = (options) => {
  const browser = options.browser ?? globalThis.window;
  return {
    root: options.root ?? browser?.document,
    browser,
    bootstrap: options.bootstrap ?? browser?.bootstrap,
    handleError: options.handleError,
    usuarioService: options.usuarioService ?? usuarioService,
    perfilDocenteService: options.perfilDocenteService ?? perfilDocenteService,
    alertUI: options.alertUI ?? alertUI,
    debounce: options.debounce ?? debounce,
    emptyStateUI: options.emptyStateUI ?? emptyStateUI,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingDeletes: new Set(), pendingDetails: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.usuarios = [];
  context.state.currentPage = 1;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    usuarioFilter.validateDom(dom.components.usuarioFilter) &&
    paginationComponent.validateDom(dom.components.pagination) &&
    usuarioList.validateDom(dom.components.usuarioList) &&
    usuarioDetalle.validateDom(dom.components.usuarioDetalle);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderUsers = (context) => {
  usuarioList.renderUsers(context.components.usuarioList, context.state.usuarios);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadUsuarios = async (context) => {
  const requestId = (context.state.listRequestId ?? 0) + 1;
  context.state.listRequestId = requestId;
  try {
    const result = await context.dependencies.usuarioService.getAll(usuarioFilter.getQuery(context.components.usuarioFilter, context.state.currentPage));
    if (requestId !== context.state.listRequestId)
      return { success: true };
    if (!paginationComponent.validateResult(result) || result.page !== context.state.currentPage)
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    const lastPage = Math.max(1, result.totalPages);
    if (context.state.currentPage > lastPage) {
      context.state.currentPage = lastPage;
      return await loadUsuarios(context);
    }
    context.state.usuarios = result.items;
    renderUsers(context);
    paginationComponent.renderPagination(context.components.pagination, result, handlePageChange.bind(null, context));
    return { success: true };
  }
  catch (error) {
    if (requestId !== context.state.listRequestId)
      return { success: true };
    return context.onError(error);
  }
};

const handleCriteriaChange = async (context) => {
  context.state.currentPage = 1;
  return await loadUsuarios(context);
};

const handlePageChange = async (context, page) => {
  context.state.currentPage = page;
  return await loadUsuarios(context);
};

const handleEdit = (context, id) => {
  context.dependencies.browser.location.href = `/Usuario/EditarUsuario/${id}`;
  return true;
};

const handleProfileEdit = (context, perfilDocenteId) => {
  context.dependencies.browser.location.href = `/PerfilDocente/Editar/${perfilDocenteId}`;
  return true;
};

const handleDetail = async (context, usuarioId, perfilDocenteId) => {
  if (context.state.pendingDetails.has(usuarioId))
    return { success: false, reason: "busy" };
  context.state.pendingDetails.add(usuarioId);
  try {
    const usuario = await context.dependencies.usuarioService.getById(usuarioId);
    if (!usuario || Number(usuario.id) !== usuarioId)
      throw errors.createClientError(new Error("El detalle del usuario no coincide con la fila seleccionada."));
    const perfil = perfilDocenteId > 0
      ? await context.dependencies.perfilDocenteService.getById(perfilDocenteId) : null;
    if (perfil && (Number(perfil.id) !== perfilDocenteId || Number(perfil.personaId) !== Number(usuario.personaId)))
      throw errors.createClientError(new Error("El perfil docente no corresponde al usuario seleccionado."));
    usuarioDetalle.render(context.components.usuarioDetalle, usuario, perfil);
    return { success: true };
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
  finally {
    context.state.pendingDetails.delete(usuarioId);
  }
};

const handleProfileReactivate = async (context, personaId, button) => {
  button.disabled = true;
  try {
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Reactivar perfil docente",
      message: "Se reactivará el perfil docente existente sin cambiar sus datos.",
      confirmText: "Reactivar perfil",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    await context.dependencies.perfilDocenteService.reactivar(personaId);
    return await loadUsuarios(context);
  }
  catch (error) {
    return context.onError(error);
  }
  finally {
    button.disabled = false;
  }
};

const handleProfileDelete = async (context, id) => {
  if (!Number.isInteger(id) || id <= 0 || context.state.pendingDeletes.has(`perfil:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`perfil:${id}`);
  try {
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Desactivar perfil docente",
      message: "¿Deseas desactivar este perfil docente? La cuenta del usuario seguirá activa.",
      confirmText: "Sí, desactivar",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    await context.dependencies.perfilDocenteService.delete(id);
    await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.DELETE);
    return await loadUsuarios(context);
  }
  catch (error) {
    if (error?.status === 409) {
      await context.dependencies.alertUI.error("No se puede desactivar el perfil docente porque tiene asignaciones de revisión vigentes.");
      return { success: false, reason: "conflict" };
    }
    return context.onError(error);
  }
  finally {
    context.state.pendingDeletes.delete(`perfil:${id}`);
  }
};

const handleDelete = async (context, id) => {
  if (context.state.pendingDeletes.has(`handleDelete:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`handleDelete:${id}`);
  try {
    let reloaded = true;
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Desactivar usuario",
      message: "¿Deseas desactivar este usuario?",
      confirmText: "Sí, desactivar",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    try {
      await context.dependencies.usuarioService.delete(id);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.DELETE);
      reloaded = (await loadUsuarios(context))?.success !== false;
    }
    catch (error) {
      if (error?.status === 409) {
        await context.dependencies.alertUI.error("No se puede desactivar el usuario mientras tenga un perfil docente activo, asignaciones activas o revisiones pendientes.");
        return { success: false, reason: "conflict" };
      }
      return context.onError(error);
    }
    return { success: true, reloaded };
  }
  finally {
    context.state.pendingDeletes.delete(`handleDelete:${id}`);
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  usuarioFilter.initEvents(context.components.usuarioFilter, handleCriteriaChange.bind(null, context));
  usuarioList.initEvent(context.components.usuarioList, {
    onEdit: handleEdit.bind(null, context),
    onDelete: handleDelete.bind(null, context),
    onProfileEdit: handleProfileEdit.bind(null, context),
    onProfileDelete: handleProfileDelete.bind(null, context),
    onProfileReactivate: handleProfileReactivate.bind(null, context),
    onDetail: handleDetail.bind(null, context)
  });
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.usuarioFilter = usuarioFilter.init(context.dom.components.usuarioFilter, context.dependencies, context.onError, handleCriteriaChange.bind(null, context));
  if (!context.components.usuarioFilter)
    return false;
  context.components.pagination = paginationComponent.init(context.dom.components.pagination, context.dependencies, context.onError);
  if (!context.components.pagination)
    return false;
  context.components.usuarioList = usuarioList.init(context.dom.components.usuarioList, context.dependencies, context.onError);
  if (!context.components.usuarioList)
    return false;
  context.components.usuarioDetalle = usuarioDetalle.init(context.dom.components.usuarioDetalle, context.dependencies);
  if (!context.components.usuarioDetalle)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initEvents(context);
  const roles = await context.dependencies.usuarioService.getRolesDisponibles();
  usuarioFilter.renderRoles(context.components.usuarioFilter, roles);
  return await loadUsuarios(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initUsuariosPageDom(dependencies.root);
  if (!validateDom(dom))
    return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  initializeState(context);
  if (!initComponents(context))
    return { success: false, reason: "dom" };
  const result = await initializePage(context);
  if (result === false || result === null)
    return { success: false, reason: "initialization" };
  else if (result?.success === false)
    return result;
  return { success: true };
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePageFlow(dependencies);
    return result;
  }
  catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
