import rules from "../../../components/ui/forms/commonValidationRules.js";

const validateProfile = (request) => {
  const errors = {};
  const add = (field, message) => {
    if (message) errors[field] = message;
  };
  add("cedula", rules.digits(request.cedula, "La cédula"));
  add("nombres", rules.personName(request.nombres, "Los nombres"));
  add("apellidos", rules.personName(request.apellidos, "Los apellidos"));
  add("correoPersonal", rules.email(request.correoPersonal, { required: true }));
  add("correoInstitucional", rules.email(request.correoInstitucional));
  add("telefono", rules.digits(request.telefono, "El teléfono"));
  if (request.tienePerfilDocente) {
    add("tituloTercerNivel", rules.text(request.tituloTercerNivel, "El título de tercer nivel", 200));
    if (request.tituloTercerNivel?.trim().toLowerCase() === "pendiente de completar")
      errors.tituloTercerNivel = "Debe ingresar el título de tercer nivel.";
    add("tituloCuartoNivel", rules.text(request.tituloCuartoNivel, "El título de cuarto nivel", 200, { required: false }));
    add("tipoTrabajoTitulacionId", rules.positiveId(request.tipoTrabajoTitulacionId, "El tipo de trabajo de titulación"));
    add("areasConocimientoIds", rules.positiveDistinctIds(request.areasConocimientoIds, "área de conocimiento", "áreas de conocimiento"));
  }
  return errors;
};

const validatePassword = (request) => {
  const errors = {};
  if (!request.contrasenaActual)
    errors.contrasenaActual = "La contraseña actual es obligatoria.";
  const password = rules.strongPassword(request.nuevaContrasena);
  if (password) errors.nuevaContrasena = password;
  if (!request.confirmarContrasena)
    errors.confirmarContrasena = "La confirmación de la contraseña es obligatoria.";
  else if (request.confirmarContrasena !== request.nuevaContrasena)
    errors.confirmarContrasena = "La confirmación debe coincidir con la nueva contraseña.";
  return errors;
};

export default { validateProfile, validatePassword };
