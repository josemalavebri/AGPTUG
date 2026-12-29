import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request) => {
  const message = rules.text(request.nombre, "El nombre", 150);
  return message ? { nombre: message } : {};
};

export default { validate };
