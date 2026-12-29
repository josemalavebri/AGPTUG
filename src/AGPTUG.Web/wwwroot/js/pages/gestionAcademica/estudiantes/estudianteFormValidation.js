import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request) => {
  const errors = {};
  const add = (field, message) => {
    if (message) errors[field] = message;
  };
  add("cedula", rules.digits(request.cedula, "La cédula"));
  add("nombres", rules.text(request.nombres, "Los nombres", 100));
  add("apellidos", rules.text(request.apellidos, "Los apellidos", 100));
  add("correoPersonal", rules.email(request.correoPersonal, { required: true }));
  add("correoInstitucional", rules.email(request.correoInstitucional, { required: true }));
  add("telefono", rules.digits(request.telefono, "El teléfono"));
  add("carreraId", rules.positiveId(request.carreraId, "La carrera"));
  return errors;
};

export default { validate };
