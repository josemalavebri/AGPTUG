// ======================================================
// OBTENCIÓN Y VALIDACIÓN DEL DOM
// ======================================================

const initSimilitudDom = (root) => {
  return {
    app: root.querySelector('#app[data-page="similitudPage"]'),
    resultados: { contenedor: root.getElementById("resultadosPropuestas") },
    input: root.getElementById("txtPropuestas"),
    btnBuscar: root.getElementById("btnBuscar"),
    btnCancelar: root.getElementById("btnCancelar"),
    connectionStatus: root.getElementById("connectionStatus"),
  };
};

const validateDom = (dom) => Object.values(dom).every(Boolean) && Boolean(dom.resultados.contenedor);

export default { initSimilitudDom, validateDom };
