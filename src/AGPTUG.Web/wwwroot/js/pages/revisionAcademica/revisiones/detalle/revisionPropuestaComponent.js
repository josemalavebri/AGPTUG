const propuestaId = document.querySelector("#propuestaId");
const propuestaCiclo = document.querySelector("#propuestaCiclo");
const propuestaFechaRegistro = document.querySelector(
  "#propuestaFechaRegistro",
);
const propuestaEstado = document.querySelector("#propuestaEstado");
const propuestaPiloto = document.querySelector("#propuestaPiloto");

const formatDate = (date) => {
  if (!date) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(date));
};

const render = (propuesta) => {
  propuestaId.textContent = propuesta.id;
  propuestaCiclo.textContent = propuesta.cicloAcademico || "—";
  propuestaFechaRegistro.textContent = formatDate(propuesta.fechaRegistro);

  propuestaEstado.textContent = propuesta.activa ? "Activa" : "Inactiva";

  propuestaEstado.className = propuesta.activa
    ? "text-success fw-medium"
    : "text-danger fw-medium";

  propuestaPiloto.textContent = propuesta.pilotoId ? "Sí" : "No";
};

export default { render };
