// ======================================================
// IMPORTACIONES
// ======================================================

import lineasFilter from "./lineasInvestigacionFilterComponent.js";
import sorting from "../../../components/data/sorting.js";
import lineasList from "./lineasInvestigacionListComponent.js";
import lineaForm from "./lineaInvestigacionFormComponent.js";
import sublineaForm from "./sublineaInvestigacionFormComponent.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import lineasService from "../../../services/gestionInvestigacion/lineasInvestigacionService.js";
import sublineasService from "../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import emptyStateUI from "../../../components/ui/feedback/emptyState.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import pageDom from "./lineasInvestigacionDom.js";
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
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES,
    lineasService: options.lineasService ?? lineasService,
    sublineasService: options.sublineasService ?? sublineasService,
    emptyStateUI: options.emptyStateUI ?? emptyStateUI,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingDeletes: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.lineas = [];
  context.state.sublineasCache = new Map();
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.createLineaButton && dom.appRoot) &&
    lineasFilter.validateDom(dom.components.lineasFilter) &&
    lineasList.validateDom(dom.components.lineasList) &&
    lineaForm.validateDom(dom.components.lineaForm) &&
    sublineaForm.validateDom(dom.components.sublineaForm);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderLineas = (context) => {
  lineasList.renderLineas(context.components.lineasList, lineasFilter.filterLineas(context.components.lineasFilter, context.state.lineas), context.state.sublineasCache);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadLineas = async (context) => {
  try {
    const { current, value: lineas } = await sorting.latest(context.sorting,
      () => context.dependencies.lineasService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(lineas))
      throw errors.createClientError(new Error("La respuesta del listado no es válida."));
    context.state.lineas = lineas;
    renderLineas(context);
    return { success: true };
  }
  catch (error) {
    return context.onError(error);
  }
};

const loadSublineas = async (context, lineaId) => {
  const sublineas = await context.dependencies.sublineasService.getByLineaId(lineaId);
  if (!Array.isArray(sublineas))
    throw errors.createClientError(new Error("La respuesta del listado no es válida."));
  context.state.sublineasCache.set(Number(lineaId), sublineas);
  const linea = context.state.lineas.find((item) => item.id === Number(lineaId));
  if (linea) {
    linea.totalSublineas = sublineas.length;
    lineasList.renderSublineas(context.components.lineasList, linea, sublineas);
  }
  return { success: true };
};

const handleToggleSublineas = async (context, lineaId) => {
  if (context.state.sublineasCache.has(lineaId))
    return false;
  try {
    await loadSublineas(context, lineaId);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleCreateLinea = (context) => {
  lineaForm.openCreate(context.components.lineaForm);
  return true;
};

const handleEditLinea = async (context, id) => {
  try {
    const linea = await context.dependencies.lineasService.getById(id);
    lineaForm.openEdit(context.components.lineaForm, linea);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleDeleteLinea = async (context, id) => {
  if (context.state.pendingDeletes.has(`handleDeleteLinea:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`handleDeleteLinea:${id}`);
  try {
    let reloaded = true;
    const linea = context.state.lineas.find((item) => item.id === id);
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Eliminar línea",
      message: `¿Desea eliminar la línea "${linea?.nombre ?? ""}"?`,
      confirmText: "Sí, eliminar",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    try {
      await context.dependencies.lineasService.delete(id);
      reloaded = (await loadLineas(context))?.success !== false;
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.DELETE);
    }
    catch (error) {
      return context.onError(error);
    }
    return { success: true, reloaded };
  }
  finally {
    context.state.pendingDeletes.delete(`handleDeleteLinea:${id}`);
  }
};

const handleCreateSublinea = (context) => {
  sublineaForm.openCreate(context.components.sublineaForm, context.state.lineas);
  return true;
};

const handleEditSublinea = async (context, id) => {
  try {
    const sublinea = await context.dependencies.sublineasService.getById(id);
    sublineaForm.openEdit(context.components.sublineaForm, sublinea, context.state.lineas);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleDeleteSublinea = async (context, id) => {
  if (context.state.pendingDeletes.has(`handleDeleteSublinea:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`handleDeleteSublinea:${id}`);
  try {
    let reloaded = true;
    const sublinea = [...context.state.sublineasCache.values()].flat().find((item) => item.id === id);
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "Eliminar sublínea",
      message: `¿Desea eliminar la sublínea "${sublinea?.nombre ?? ""}"?`,
      confirmText: "Sí, eliminar",
      cancelText: "Cancelar"
    });
    if (!confirmed)
      return false;
    try {
      await context.dependencies.sublineasService.delete(id);
      context.state.sublineasCache.clear();
      reloaded = (await loadLineas(context))?.success !== false;
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.DELETE);
    }
    catch (error) {
      return context.onError(error);
    }
    return { success: true, reloaded };
  }
  finally {
    context.state.pendingDeletes.delete(`handleDeleteSublinea:${id}`);
  }
};

const handleSaveLinea = async (context, { id, request }) => {
  let reloaded = true;
  lineaForm.setLoading(context.components.lineaForm, true);
  try {
    if (id) {
      await context.dependencies.lineasService.update(id, request);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.UPDATE);
    }
    else {
      await context.dependencies.lineasService.create(request);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.SAVE);
    }
    context.state.sublineasCache.clear();
    lineaForm.close(context.components.lineaForm);
    reloaded = (await loadLineas(context))?.success !== false;
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => lineaForm.showServerErrors(context.components.lineaForm, error) });
  }
  finally {
    lineaForm.setLoading(context.components.lineaForm, false);
  }
  return { success: true, reloaded };
};

const handleSaveSublinea = async (context, { id, request }) => {
  let reloaded = true;
  sublineaForm.setLoading(context.components.sublineaForm, true);
  try {
    if (id) {
      await context.dependencies.sublineasService.update(id, request);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.UPDATE);
    }
    else {
      await context.dependencies.sublineasService.create(request);
      await context.dependencies.alertUI.success(context.dependencies.MESSAGES.SUCCESS.SAVE);
    }
    context.state.sublineasCache.clear();
    sublineaForm.close(context.components.sublineaForm);
    reloaded = (await loadLineas(context))?.success !== false;
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => sublineaForm.showServerErrors(context.components.sublineaForm, error) });
  }
  finally {
    sublineaForm.setLoading(context.components.sublineaForm, false);
  }
  return { success: true, reloaded };
};

const handleCreateLineaClick = async (context, ...args) => {
  try {
    return await handleCreateLinea(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleCreateSublineaClick = async (context, ...args) => {
  try {
    return await handleCreateSublinea(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initCreateLineaButtonClickEvent = (context) => {
  context.dom.createLineaButton?.addEventListener("click", handleCreateLineaClick.bind(null, context));
  return true;
};

const initCreateSublineaButtonClickEvent = (context) => {
  context.dom.createSublineaButton?.addEventListener("click", handleCreateSublineaClick.bind(null, context));
  return true;
};

const initEvents = (context) => {
  lineasFilter.initEvents(context.components.lineasFilter, renderLineas.bind(null, context));
  lineasList.initEvent(context.components.lineasList, {
    onToggleSublineas: handleToggleSublineas.bind(null, context),
    onEdit: handleEditLinea.bind(null, context),
    onDelete: handleDeleteLinea.bind(null, context),
    onEditSublinea: handleEditSublinea.bind(null, context),
    onDeleteSublinea: handleDeleteSublinea.bind(null, context)
  });
  lineaForm.initEvents(context.components.lineaForm, handleSaveLinea.bind(null, context));
  sublineaForm.initEvents(context.components.sublineaForm, handleSaveSublinea.bind(null, context));
  initCreateLineaButtonClickEvent(context);
  initCreateSublineaButtonClickEvent(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.lineasFilter = lineasFilter.init(context.dom.components.lineasFilter, context.dependencies, context.onError);
  if (!context.components.lineasFilter)
    return false;
  context.components.lineasList = lineasList.init(context.dom.components.lineasList, context.dependencies, context.onError);
  if (!context.components.lineasList)
    return false;
  context.components.lineaForm = lineaForm.init(context.dom.components.lineaForm, context.dependencies, context.onError);
  if (!context.components.lineaForm)
    return false;
  context.components.sublineaForm = sublineaForm.init(context.dom.components.sublineaForm, context.dependencies, context.onError);
  if (!context.components.sublineaForm)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  if (!context.dom.lineasTableBodyElement || !context.dom.lineaFormElement || !context.dom.sublineaFormElement) {
    return false;
  }
  context.sorting = sorting.initPage(context.dependencies.root, loadLineas.bind(null, context), "#resetLineasFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  return await loadLineas(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initLineasInvestigacionPageDom(dependencies.root);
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
