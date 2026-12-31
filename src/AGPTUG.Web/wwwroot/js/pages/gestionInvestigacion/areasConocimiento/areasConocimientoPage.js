// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import emptyStateUI from "../../../components/ui/feedback/emptyState.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
import { MESSAGES } from "../../../constants/messages.js";
import errors from "../../../infrastructure/errors.js";
import areasService from "../../../services/gestionInvestigacion/areasConocimientoService.js";
import { initDom, validateDom } from "./areasConocimientoDom.js";
import areasFilter from "./areasConocimientoFilterComponent.js";
import areasList from "./areasConocimientoListComponent.js";
import areaForm from "./areaConocimientoFormComponent.js";
import sorting from "../../../components/data/sorting.js";

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const getDependencies = (options) => {
  const browser = globalThis.window;
  return {
    root: options.root ?? browser?.document,
    service: options.service ?? areasService,
    alerts: options.alerts ?? alertUI,
    emptyState: options.emptyState ?? emptyStateUI,
    validationErrors: options.validationErrors ?? showValidationErrors,
    messages: options.messages ?? MESSAGES,
    modalFactory: options.modalFactory ?? browser?.bootstrap?.Modal,
    handleError: options.handleError,
  };
};

const createState = () => {
  return { areas: [], deletingIds: new Set() };
};

const createPageContext = (dom, dependencies) => {
  return {
    dom,
    dependencies,
    state: createState(),
  };
};

// ======================================================
// RENDERIZADO
// ======================================================

const renderAreas = (context) => {
  pagination.render(context, areasFilter.filterAreas(context.filters, context.state.areas), areasList.renderAreas.bind(null, context.list));
};

// ======================================================
// CARGA Y ESCRITURA DE DATOS
// ======================================================

const loadAreas = async (context) => {
  try {
    const { current, value: areas } = await sorting.latest(context.sorting,
      () => context.dependencies.service.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(areas)) {
      throw errors.createClientError(new Error("La respuesta de áreas debe ser una lista."));
    }

    context.state.areas = areas;
    renderAreas(context);
    return { success: true };
  } catch (error) {
    if (!error?.code && !error?.status) return handleComponentError(context, error);
    return context.dependencies.handleError(error);
  }
};

const saveArea = async (context, { id, request }) => {
  try {
    if (id !== null) {
      await context.dependencies.service.update(id, request);
    } else {
      await context.dependencies.service.create(request);
    }
    return { success: true };
  } catch (error) {
    return context.dependencies.handleError(error, {
      renderValidation: areaForm.renderServerErrors.bind(null, context.form),
    });
  }
};

const deleteArea = async (context, id) => {
  try {
    await context.dependencies.service.delete(id);
  } catch (error) {
    return context.dependencies.handleError(error);
  }

  context.state.areas = context.state.areas.filter((area) => area.id !== id);
  renderAreas(context);
  return { success: true };
};

// ======================================================
// ACCIONES DE LA PÁGINA
// ======================================================

const handleComponentError = (context, error) => {
  return context.dependencies.handleError(errors.createClientError(error));
};

const handleCreateArea = (context) => {
  try {
    return areaForm.openCreate(context.form)
      ? { success: true }
      : { success: false, reason: "busy" };
  } catch (error) {
    return handleComponentError(context, error);
  }
};

const handleEditArea = (context, id) => {
  const area = context.state.areas.find((item) => item.id === id);
  if (!area) return { success: false, reason: "notFound" };
  return areaForm.openEdit(context.form, area)
    ? { success: true }
    : { success: false, reason: "busy" };
};

const handleSubmitArea = async (context, data) => {
  const result = await saveArea(context, data);
  if (!result.success) return result;

  areaForm.close(context.form);
  const messages = context.dependencies.messages;
  await context.dependencies.alerts.success(data.id !== null ? messages.SUCCESS.UPDATE : messages.SUCCESS.SAVE);
  const reload = await loadAreas(context);
  return { success: true, reloaded: reload.success };
};

const handleDeleteArea = async (context, id) => {
  const area = context.state.areas.find((item) => item.id === id);
  if (!area) return { success: false, reason: "notFound" };
  if (context.state.deletingIds.has(id)) return { success: false, reason: "busy" };

  context.state.deletingIds.add(id);
  try {
    const confirmed = await context.dependencies.alerts.confirm({
      title: "Eliminar área de conocimiento",
      message: `¿Desea eliminar el área "${area.nombre}"?`,
      confirmText: "Sí, eliminar",
      cancelText: "Cancelar",
    });
    if (!confirmed) return { success: false, reason: "cancelled" };

    const result = await deleteArea(context, id);
    if (!result.success) return result;

    await context.dependencies.alerts.success(context.dependencies.messages.SUCCESS.DELETE);
    const reload = await loadAreas(context);
    return { success: true, reloaded: reload.success };
  } finally {
    context.state.deletingIds.delete(id);
  }
};

// ======================================================
// INICIALIZACIÓN DE EVENTOS
// ======================================================

const initEvent = (context) => {
  context.dom.createButton.addEventListener("click", handleCreateArea.bind(null, context));
  return true;
};

// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.form = areaForm.init(context.dom, {
    modalFactory: context.dependencies.modalFactory,
    validationErrors: context.dependencies.validationErrors,
  }, handleSubmitArea.bind(null, context), handleComponentError.bind(null, context));
  context.filters = areasFilter.init(context.dom, renderAreas.bind(null, context), handleComponentError.bind(null, context));
  context.list = areasList.init(context.dom, context.dependencies.emptyState, {
    onEdit: handleEditArea.bind(null, context),
    onDelete: handleDeleteArea.bind(null, context),
  }, handleComponentError.bind(null, context));
  return Boolean(context.form && context.filters && context.list);
};

// ======================================================
// INICIALIZACIÓN DE LA PÁGINA
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = initDom(dependencies.root);
  if (!validateDom(dom)) return { success: false, reason: "dom" };
  if (!dependencies.modalFactory) return { success: false, reason: "dependency" };

  const context = createPageContext(dom, dependencies);
  if (!initComponents(context)) return { success: false, reason: "invalid" };
  context.sorting = sorting.initPage(dependencies.root, loadAreas.bind(null, context), "#resetAreasFiltersButton");
  if (!context.sorting) return { success: false, reason: "dom" };
  if (!initEvent(context)) return { success: false, reason: "invalid" };

  return await loadAreas(context);
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function") {
    return { success: false, reason: "dependency" };
  }

  try {
    const result = await initializePageFlow(dependencies);
    return result;
  } catch (error) {
    return dependencies.handleError(errors.createClientError(error));
  }
};

export default { init };
