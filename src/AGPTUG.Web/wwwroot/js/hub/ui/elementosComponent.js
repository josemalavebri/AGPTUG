// ======================================================
// OBTENCIÓN Y VALIDACIÓN DEL DOM
// ======================================================

const initDom = (root) => {
  return {
    app: root.querySelector('#app[data-page="similitudPage"]'),
    contenedor: root.getElementById("resultadosPropuestas"),
    input: root.getElementById("txtPropuestas"),
    btnBuscar: root.getElementById("btnBuscar"),
    btnCancelar: root.getElementById("btnCancelar"),
    connectionStatus: root.getElementById("connectionStatus"),
  };
};

const validateDom = (dom) => Object.values(dom).every(Boolean);

export default { initDom, validateDom };
