import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request) => {
  const errors = {};
  const nombre = rules.text(request.nombre, "El nombre", 100);
  const estado = rules.positiveId(request.estadoCicloId, "El estado del ciclo");
  if (nombre) errors.nombre = nombre;
  if (!request.fechaInicio) errors.fechaInicio = "La fecha de inicio es obligatoria.";
  if (!request.fechaFin) errors.fechaFin = "La fecha de fin es obligatoria.";
  else if (request.fechaInicio && request.fechaFin <= request.fechaInicio)
    errors.fechaFin = "La fecha de fin debe ser posterior a la fecha de inicio.";
  if (estado) errors.estadoCicloId = estado;
  return errors;
};

export default { validate };
