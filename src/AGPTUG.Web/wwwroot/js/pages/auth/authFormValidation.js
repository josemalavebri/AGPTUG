import rules from "../../components/ui/forms/commonValidationRules.js";

const validate = (request) => {
  const errors = {};
  const identificador = rules.text(request.identificador.trim(), "El identificador", 150);
  const password = rules.text(request.password, "La contraseña", 100);
  if (identificador) errors.identificador = identificador;
  if (password) errors.password = password;
  return errors;
};

export default { validate };
