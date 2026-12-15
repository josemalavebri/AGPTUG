const asignacionRevisor = document.querySelector("#asignacionRevisor");
const asignacionEstado = document.querySelector("#asignacionEstado");
const asignacionFecha = document.querySelector("#asignacionFecha");
const asignacionFechaFinalizacion = document.querySelector(
  "#asignacionFechaFinalizacion",
);

const formatDate = (date) => {
  if (!date) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(date));
};

const getStatusClass = (estado) => {
  const classes = {
    Pendiente: "bg-secondary",
    Asignado: "bg-success",
    "Pendiente-Cambio-Asignacion": "bg-warning text-dark",
  };

  return classes[estado] ?? "bg-secondary";
};

const render = (asignacion) => {
  asignacionRevisor.textContent = asignacion.revisor || "—";

  asignacionEstado.textContent = asignacion.estadoAsignacion || "Sin estado";
  asignacionEstado.className = `badge ${getStatusClass(asignacion.estadoAsignacion)}`;

  asignacionFecha.textContent = formatDate(asignacion.fechaAsignacion);
  asignacionFechaFinalizacion.textContent = formatDate(
    asignacion.fechaFinalizacion,
  );
};

export default { render };
