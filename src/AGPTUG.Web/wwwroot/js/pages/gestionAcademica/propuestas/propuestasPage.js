// ======================================================
// IMPORTACIONES
// ======================================================

import pagination from "../../../components/data/localPagination.js";
import { normalizeSearchText } from "../../../utils/presentation/text.js";
import propuestasListComponent from "./propuestasListComponent.js";
import propuestaFiltersComponent from "./propuestaFiltersComponent.js";
import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import emptyStateUI from "../../../components/ui/feedback/emptyState.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./propuestasDom.js";
import errors from "../../../infrastructure/errors.js";
import sorting from "../../../components/data/sorting.js";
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
    propuestaService: options.propuestaService ?? propuestaService,
    emptyStateUI: options.emptyStateUI ?? emptyStateUI,
    alertUI: options.alertUI ?? alertUI,
    MESSAGES: options.MESSAGES ?? MESSAGES,
  };
};

const createContext = (dom, dependencies, onError) => {
  return {
    dom,
    dependencies,
    onError,
    state: { pendingDeletes: new Set() },
    components: {},
  };
};

const initializeState = (context) => {
  context.state.propuestas = [];
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return (
    Boolean(dom && dom.appRoot) &&
    propuestasListComponent.validateDom(
      dom.components.propuestasListComponent,
    ) &&
    propuestaFiltersComponent.validateDom(
      dom.components.propuestaFiltersComponent,
    )
  );
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const matchesSearch = (context, propuesta, termino) => {
  if (!termino) return true;
  const participantes = (propuesta.participantes ?? [])
    .map((participante) =>
      [
        participante.nombres,
        participante.apellidos,
        participante.cedula,
        participante.correo,
      ]
        .filter(Boolean)
        .join(" "),
    )
    .join(" ");
  const contenido = [propuesta.titulo, propuesta.cicloAcademico, participantes]
    .filter(Boolean)
    .join(" ")
    .toLowerCase();
  return contenido.includes(termino);
};

const filterPropuestas = (context, filtros) => {
  return context.state.propuestas.filter((propuesta) => {
    const matchesText = matchesSearch(
      context,
      propuesta,
      normalizeSearchText(filtros.buscar),
    );
    const matchesVigencia =
      !filtros.vigente || String(propuesta.vigente) === filtros.vigente;
    const matchesAntecedente =
      !filtros.antecedente || String(propuesta.tieneAntecedentePiloto) === filtros.antecedente;
    return matchesText && matchesVigencia && matchesAntecedente;
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderPropuestas = (context, filtros = { buscar: "", vigente: "" }) => {
  const resultados = filterPropuestas(context, filtros);
  const emptyMessage =
    context.state.propuestas.length === 0
      ? "No hay propuestas registradas."
      : "No hay propuestas que coincidan con los filtros.";
  pagination.render(context, resultados, items => propuestasListComponent.render(context.components.propuestaList, items, emptyMessage));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(
    errors.normalizeClientError(error),
    options,
  );
};

const loadPropuestas = async (context) => {
  try {
    propuestasListComponent.showMessage(
      context.components.propuestaList,
      "Cargando propuestas...",
    );
    const { current, value: propuestas } = await sorting.latest(context.sorting,
      () => context.dependencies.propuestaService.getAll({ orden: sorting.getDirection(context.sorting) }));
    if (!current) return { success: false, reason: "superseded" };
    if (!Array.isArray(propuestas))
      throw errors.createClientError(
        new Error("La respuesta del listado no es válida."),
      );
    context.state.propuestas = propuestas;
    renderPropuestas(
      context,
      propuestaFiltersComponent.getFilters(context.components.propuestaFilters),
    );
  } catch (error) {
    return context.onError(error);
  }
  return { success: true };
};

const handleDelete = async (context, id) => {
  if (context.state.pendingDeletes.has(`handleDelete:${id}`))
    return { success: false, reason: "busy" };
  context.state.pendingDeletes.add(`handleDelete:${id}`);
  try {
    const propuesta = context.state.propuestas.find((item) => item.id === id);
    if (!propuesta) return false;
    const confirmed = await context.dependencies.alertUI.confirm({
      title: "¿Eliminar propuesta?",
      message: `¿Estás seguro de que deseas eliminar la propuesta "${propuesta.titulo}"?`,
      confirmText: "Sí, eliminar",
      cancelText: "Cancelar",
    });
    if (!confirmed) return false;
    try {
      await context.dependencies.propuestaService.delete(id);
      context.state.propuestas = context.state.propuestas.filter(
        (item) => item.id !== id,
      );
      renderPropuestas(
        context,
        propuestaFiltersComponent.getFilters(
          context.components.propuestaFilters,
        ),
      );
      await context.dependencies.alertUI.success(
        "Propuesta eliminada correctamente.",
      );
    } catch (error) {
      return context.onError(error);
    }
    return { success: true };
  } finally {
    context.state.pendingDeletes.delete(`handleDelete:${id}`);
  }
};

const handleRefreshClick = async (context, ...args) => {
  try {
    return await loadPropuestas(context, ...args);
  } catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  const refreshButton = context.dom.refreshPropuestasButtonElement;
  initRefreshButtonClickEvent(context, refreshButton);
  propuestasListComponent.initEvent(context.components.propuestaList, {
    onEdit: (id) => {
      context.dependencies.browser.location.href = `/Propuesta/EditarPropuesta/${id}`;
    },
    onDelete: handleDelete.bind(null, context),
  });
  return true;
};

const initRefreshButtonClickEvent = (context, refreshButton) => {
  refreshButton?.addEventListener(
    "click",
    handleRefreshClick.bind(null, context),
  );
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.propuestaList = propuestasListComponent.init(
    context.dom.components.propuestasListComponent,
    context.dependencies,
    context.onError,
  );
  if (!context.components.propuestaList) return false;
  context.components.propuestaFilters = propuestaFiltersComponent.init(
    context.dom.components.propuestaFiltersComponent,
    context.dependencies,
    context.onError,
    {
      onChange: renderPropuestas.bind(null, context),
    },
  );
  if (!context.components.propuestaFilters) return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  if (
    !context.components.propuestaList ||
    !context.components.propuestaFilters
  ) {
    return false;
  }
  context.sorting = sorting.initPage(context.dependencies.root, loadPropuestas.bind(null, context), "#resetFiltersButton");
  if (!context.sorting) return false;
  initEvents(context);
  return await loadPropuestas(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initPropuestasPageDom(dependencies.root);
  if (!validateDom(dom)) return { success: false, reason: "dom" };
  const context = createContext(dom, dependencies, dependencies.handleError);
  context.onError = handleModuleError.bind(null, context);
  initializeState(context);
  if (!initComponents(context)) return { success: false, reason: "dom" };
  const result = await initializePage(context);
  if (result === false || result === null)
    return { success: false, reason: "initialization" };
  else if (result?.success === false) return result;
  return { success: true };
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePageFlow(dependencies);
    return result;
  } catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
