import errors from "../../../infrastructure/errors.js";
import similitudService from "../../../services/herramientas/similitudService.js";
import similitudDom from "./similitudDom.js";
import resultados from "./similitudResultadosComponent.js";

// Inicialización y acciones

const init = async (options = {}) => {
  const dependencies = {
    root: options.root ?? globalThis.window?.document,
    signalR: options.signalR ?? globalThis.window?.signalR,
    handleError: options.handleError
  };
  if (typeof dependencies.handleError !== "function") {
    return { success: false, reason: "dependency" };
  }

  try {
    const dom = dependencies.root && similitudDom.initSimilitudDom(dependencies.root);
    if (!dom || !similitudDom.validateDom(dom)) {
      return { success: false, reason: "dom" };
    }
    if (!options.connection && !dependencies.signalR) {
      return { success: false, reason: "dependency" };
    }

    const context = createContext(dom, dependencies, options.connection);
    renderConnectionState(context, "Disconnected");
    initEvents(context);
    await similitudService.connect(context.connection);
    renderConnectionState(context, context.connection.state);
    return { success: true };
  } catch (error) {
    const result = await dependencies.handleError(errors.normalizeClientError(error));
    return result;
  }
};

const handleBuscar = async (context) => {
  const nombre = context.dom.input.value.trim();
  if (!nombre) {
    context.dom.input.focus();
    return { success: false, reason: "invalid" };
  }
  if (context.connection.state !== "Connected") {
    const result = await context.onError(errors.createNetworkError());
    return result;
  }
  if (context.state.buscando) {
    return { success: false, reason: "busy" };
  }

  context.state.buscando = true;
  context.state.cancelando = false;
  context.state.items = [];
  try {
    renderConnectionState(context, context.connection.state);
    resultados.render(context.resultados, context.state, { reset: true });
    await similitudService.buscar(context.connection, nombre);
    return { success: true };
  } catch (error) {
    const finished = await handleFinished(context, false);
    if (!finished.success) {
      return finished;
    }
    const result = await context.onError(error);
    return result;
  }
};

const handleCancelar = async (context) => {
  if (!context.state.buscando || context.state.cancelando) {
    return { success: false, reason: "busy" };
  }

  context.state.cancelando = true;
  try {
    renderConnectionState(context, context.connection.state);
    resultados.render(context.resultados, context.state);
    await similitudService.cancelar(context.connection);
    return { success: true };
  } catch (error) {
    context.state.cancelando = false;
    renderConnectionState(context, context.connection.state);
    resultados.render(context.resultados, context.state);
    const result = await context.onError(error);
    return result;
  }
};

// Eventos y estado de la página

const createContext = (dom, dependencies, connection) => {
  const onError = (error) => dependencies.handleError(errors.normalizeClientError(error));
  return {
    dom,
    connection: connection ?? similitudService.createConnection(dependencies.signalR),
    state: { items: [], buscando: false, cancelando: false },
    resultados: resultados.init(dom.resultados, dependencies, onError),
    onError
  };
};

const initEvents = (context) => {
  context.dom.btnBuscar.addEventListener("click", handleBuscar.bind(null, context));
  context.dom.btnCancelar.addEventListener("click", handleCancelar.bind(null, context));
  similitudService.subscribe(context.connection, {
    onResults: handleResults.bind(null, context),
    onFinished: handleFinished.bind(null, context, false),
    onCancelled: handleFinished.bind(null, context, true),
    onError: handleSearchError.bind(null, context),
    onReconnecting: renderConnectionState.bind(null, context, "Reconnecting"),
    onReconnected: renderConnectionState.bind(null, context, "Connected"),
    onDisconnected: handleFinished.bind(null, context, false)
  });
};

const handleResults = (context, items) => {
  if (!Array.isArray(items)) {
    return context.onError(new Error("Resultados de similitud inválidos."));
  }
  context.state.items = [...items];
  resultados.scheduleRender(context.resultados, context.state);
};

const handleFinished = async (context, cancelled = false) => {
  context.state.buscando = false;
  context.state.cancelando = false;
  try {
    renderConnectionState(context, context.connection.state);
    resultados.render(context.resultados, context.state);
    if (cancelled) {
      resultados.renderCancelled(context.resultados);
    }
    return { success: true };
  } catch (error) {
    const result = await context.onError(error);
    return result;
  }
};

const handleSearchError = async (context, message) => {
  const finished = await handleFinished(context);
  if (!finished.success) {
    return finished;
  }
  const result = await context.onError(new Error(String(message ?? "Error de comparación.")));
  return result;
};

const renderConnectionState = (context, state) => {
  const { dom } = context;
  const connected = state === "Connected";
  const reconnecting = state === "Reconnecting";
  dom.connectionStatus.textContent = connected ? "Conectado" : reconnecting ? "Reconectando..." : "Desconectado";
  dom.connectionStatus.className = `badge ${connected ? "text-bg-success" : reconnecting ? "text-bg-warning" : "text-bg-secondary"}`;
  dom.btnBuscar.disabled = !connected || context.state.buscando;
  dom.btnCancelar.disabled = !connected || !context.state.buscando || context.state.cancelando;
};

export default { init };
