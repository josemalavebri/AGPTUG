import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request) => {
  const errors = {};
  const nombre = rules.text(request.nombre, "El nombre", 150);
  const descripcion = rules.text(request.descripcion, "La descripción", 500, { required: false });
  if (nombre) errors.nombre = nombre;
  if (descripcion) errors.descripcion = descripcion;
  return errors;
};

export default { validate };
