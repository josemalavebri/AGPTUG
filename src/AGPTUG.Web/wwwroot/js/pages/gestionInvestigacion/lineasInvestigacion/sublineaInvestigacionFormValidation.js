import rules from "../../../components/ui/forms/commonValidationRules.js";
import lineaValidation from "./lineaInvestigacionFormValidation.js";

const validate = (request) => {
  const errors = lineaValidation.validate(request);
  const linea = rules.positiveId(request.lineaInvestigacionId, "La línea de investigación");
  if (linea) errors.lineaInvestigacionId = linea;
  return errors;
};

export default { validate };
