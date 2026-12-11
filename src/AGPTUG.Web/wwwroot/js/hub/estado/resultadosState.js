export let resultados = [];

export const reemplazarResultados = (top100) => {
  resultados.length = 0;

  resultados.push(...top100);
};

export const limpiarResultados = () => {
  resultados.length = 0;
};

export const obtenerResultados = () => resultados;
