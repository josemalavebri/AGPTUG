// ======================================================
// IMPORTACIONES
// ======================================================

import asignacionesListComponent from "./asignacionesListComponent.js";
import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import asignacionService from "../../../services/revisionAcademica/asignacionService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import pageDom from "./asignacionesDom.js";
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
    asignacionService: options.asignacionService ?? asignacionService,
    alertUI: options.alertUI ?? alertUI
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.appRoot) &&
    asignacionesListComponent.validateDom(dom.components.asignacionesListComponent);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadData = async (context) => {
  try {
    const { current, value: [propuestas, asignaciones] } = await sorting.latest(context.sorting,
      () => Promise.all([
        context.dependencies.propuestaService.getAll(),
        context.dependencies.asignacionService.getAll({ orden: sorting.getDirection(context.sorting) }),
      ]));
    if (!current) return { success: false, reason: "superseded" };
    asignacionesListComponent.setData(context.components.asignacionList, propuestas ?? [], asignaciones ?? []);
  }
  catch (error) {
    return context.onError(error);
  }
  return { success: true };
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.asignacionList = asignacionesListComponent.init(context.dom.components.asignacionesListComponent, context.dependencies, context.onError, {
    onAssign: (propuesta) => {
      context.dependencies.browser.location.href = `/Asignacion/Asignar?propuestaId=${propuesta.id}`;
    }
  });
  if (!context.components.asignacionList)
    return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  context.sorting = sorting.initPage(context.dependencies.root, loadData.bind(null, context));
  if (!context.sorting) return false;
  return await loadData(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const initializePageFlow = async (dependencies) => {
  const dom = pageDom.initAsignacionesPageDom(dependencies.root);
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
