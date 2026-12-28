import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request, { requirePassword = false } = {}) => {
  const errors = {};
  const add = (field, message) => {
    if (message) errors[field] = message;
  };

  if (requirePassword) add("cedula", rules.digits(request.cedula, "La cédula"));
  add("nombres", rules.personName(request.nombres, "Los nombres"));
  add("apellidos", rules.personName(request.apellidos, "Los apellidos"));
  add(
    "correoPersonal",
    rules.email(request.correoPersonal, { required: true }),
  );
  add(
    "correoInstitucional",
    rules.email(request.correoInstitucional, {
      field: "El correo institucional",
    }),
  );
  add("telefono", rules.digits(request.telefono, "El teléfono"));
  add("carreraId", rules.positiveId(request.carreraId, "La carrera"));
  add("rolesIds", rules.positiveDistinctIds(request.rolesIds, "rol", "roles"));
  if (requirePassword) add("password", rules.strongPassword(request.password));

  return errors;
};

export default { validate };
