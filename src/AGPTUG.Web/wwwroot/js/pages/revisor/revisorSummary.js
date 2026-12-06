const render = (revisores) => {
  const resumen = revisores.reduce(
    (acc, revisor) => {
      acc.asignaciones += revisor.totalAsignaciones;
      acc.pendientes += revisor.revisionesPendientes;
      acc.enProceso += revisor.revisionesEnProceso;

      return acc;
    },
    {
      asignaciones: 0,
      pendientes: 0,
      enProceso: 0,
    },
  );

  document.querySelector("#totalRevisores").textContent = revisores.length;

  document.querySelector("#totalAsignaciones").textContent =
    resumen.asignaciones;

  document.querySelector("#totalRevisionesPendientes").textContent =
    resumen.pendientes;

  document.querySelector("#totalRevisionesEnProceso").textContent =
    resumen.enProceso;
};

export default {
  render,
};
