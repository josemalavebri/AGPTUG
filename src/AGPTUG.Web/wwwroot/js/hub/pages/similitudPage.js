// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../infrastructure/errors.js";
import connectionFactory from "../signalr/signalrConnection.js";
import hubEvents from "../signalr/eventosHandler.js";
import elementos from "../ui/elementosComponent.js";
import resultadosRenderer from "../ui/resultadosRenderer.js";
import resultadosState from "../estado/resultadosState.js";
import buscarAction from "../acciones/buscarAction.js";
import cancelarAction from "../acciones/cancelarAction.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const getDependencies = (options) => {
  return {
    root: options.root ?? globalThis.window?.document,
    signalR: options.signalR ?? globalThis.window?.signalR,
    connection: options.connection,
    handleError: options.handleError,
  };
};

const createContext = (dom, dependencies) => {
  return {
    dom,
    dependencies,
    connection: dependencies.connection ?? connectionFactory.init(dependencies.signalR),
    state: { ...resultadosState.init(), buscando: false, cancelando: false },
    render: resultadosRenderer,
    renderer: null,
  };
};

const handleError = (context, error) => {
  return context.dependencies.handleError(errors.normalizeClientError(error));
};
// ======================================================
// CONEXIÓN Y ACCIONES
// ======================================================

const conectar = async (context) => {
  if (context.connection.state !== "Connected")
    await context.connection.start();
  resultadosRenderer.renderConnectionState(context.renderer, "Connected");
  return { success: true };
};

const handleBuscar = async (context) => {
  try {
    const result = await buscarAction.buscar(context);
    if (result.reason === "disconnected")
      return handleError(context, errors.createNetworkError());
    return result;
  }
  catch (error) {
    context.state.buscando = false;
    resultadosRenderer.finalizarBusqueda(context.renderer, context.state.resultados);
    resultadosRenderer.renderConnectionState(context.renderer, context.connection.state);
    return handleError(context, error);
  }
};

const handleCancelar = async (context) => {
  try {
    return await cancelarAction.cancelar(context);
  }
  catch (error) {
    context.state.cancelando = false;
    resultadosRenderer.establecerCancelacion(context.renderer, false);
    context.dom.btnCancelar.disabled = !context.state.buscando;
    return handleError(context, error);
  }
};
// ======================================================
// EVENTOS DE SIGNALR
// ======================================================

const handleResults = (context, results) => {
  try {
    if (!Array.isArray(results))
      throw errors.createClientError(new Error("Resultados de similitud inválidos."));
    resultadosState.reemplazarResultados(context.state, results);
    resultadosRenderer.programarRender(context.renderer, context.state.resultados);
    return true;
  }
  catch (error) {
    return handleError(context, error);
  }
};

const handleFinished = (context, cancelled = false) => {
  try {
    context.state.buscando = false;
    context.state.cancelando = false;
    resultadosRenderer.finalizarBusqueda(context.renderer, context.state.resultados);
    resultadosRenderer.renderConnectionState(context.renderer, context.connection.state);
    if (cancelled)
      resultadosRenderer.renderCancelled(context.renderer);
    return { success: true };
  }
  catch (error) {
    return handleError(context, error);
  }
};

const handleSearchError = async (context, message) => {
  const result = await handleFinished(context);
  if (!result.success)
    return result;
  return handleError(context, errors.createClientError(new Error(String(message ?? "Error de comparación."))));
};

const handleConnectionState = (context, state) => {
  try {
    resultadosRenderer.renderConnectionState(context.renderer, state);
    if (state === "Disconnected") {
      context.state.buscando = false;
      context.state.cancelando = false;
      resultadosRenderer.finalizarBusqueda(context.renderer, context.state.resultados);
    }
    return true;
  }
  catch (error) {
    return handleError(context, error);
  }
};

const initEvents = (context) => {
  context.dom.btnBuscar.addEventListener("click", handleBuscar.bind(null, context));
  context.dom.btnCancelar.addEventListener("click", handleCancelar.bind(null, context));
  return hubEvents.initEvents(context.connection, {
    onResults: handleResults.bind(null, context),
    onFinished: handleFinished.bind(null, context, false),
    onCancelled: handleFinished.bind(null, context, true),
    onError: handleSearchError.bind(null, context),
    onReconnecting: handleConnectionState.bind(null, context, "Reconnecting"),
    onReconnected: handleConnectionState.bind(null, context, "Connected"),
    onDisconnected: handleConnectionState.bind(null, context, "Disconnected"),
  });
};
// ======================================================
// INICIALIZACIÓN
// ======================================================

const initComponents = (context) => {
  context.renderer = resultadosRenderer.init(context.dom, context.dependencies, handleError.bind(null, context));
  if (!context.renderer)
    return false;
  resultadosRenderer.renderConnectionState(context.renderer, "Disconnected");
  return true;
};

const initializePage = async (dependencies) => {
  const dom = elementos.initDom(dependencies.root);
  if (!elementos.validateDom(dom))
    return { success: false, reason: "dom" };
  if (!dependencies.connection && !dependencies.signalR)
    return { success: false, reason: "dependency" };

  const context = createContext(dom, dependencies);
  const componentsInitialized = initComponents(context);
  if (!componentsInitialized)
    return { success: false, reason: "initialization" };
  const eventsInitialized = initEvents(context);
  if (!eventsInitialized)
    return { success: false, reason: "initialization" };

  const connectionResult = await conectar(context);
  return connectionResult;
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePage(dependencies);
    return result;
  }
  catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
