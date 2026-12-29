import rules from "../../../../components/ui/forms/commonValidationRules.js";

const validateVersion = (request) => {
  const errors = {};
  const sublinea = rules.positiveId(request.sublineaInvestigacionId, "La sublínea de investigación");
  const titulo = rules.text(request.titulo, "El título", 250);
  if (sublinea) errors.sublineaInvestigacionId = sublinea;
  if (titulo) errors.titulo = titulo;
  if (!request.objetivoGeneral) errors.objetivoGeneral = "El objetivo general es obligatorio.";
  if (!request.objetivosEspecificos) errors.objetivosEspecificos = "Los objetivos específicos son obligatorios.";
  if (!request.alcance) errors.alcance = "El alcance es obligatorio.";
  return errors;
};

const validateObservation = (value) => rules.text(value.trim(), "La observación", 1000);

export default { validateVersion, validateObservation };
