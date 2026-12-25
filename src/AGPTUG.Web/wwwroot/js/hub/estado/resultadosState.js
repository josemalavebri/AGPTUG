// ======================================================
// ESTADO DE LOS RESULTADOS
// ======================================================

const init = () => ({ resultados: [] });

const reemplazarResultados = (state, resultados) => {
  state.resultados = [...resultados];
  return true;
};

const limpiarResultados = (state) => {
  state.resultados = [];
  return true;
};

const obtenerResultados = (state) => state.resultados;

export default { init, reemplazarResultados, limpiarResultados, obtenerResultados };
