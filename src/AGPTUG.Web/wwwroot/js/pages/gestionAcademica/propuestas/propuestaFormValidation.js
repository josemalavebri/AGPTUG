import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request) => {
  const errors = {};
  const add = (field, message) => {
    if (message) errors[field] = message;
  };
  add("estudiantesIds", rules.positiveDistinctIds(request.estudiantesIds, "estudiante", "estudiantes"));
  if (request.estudiantesIds.length > 2)
    errors.estudiantesIds = "Se permiten como máximo dos estudiantes.";
  if (request.propuestaPilotoAntecedenteId !== null)
    add("propuestaPilotoAntecedenteId", rules.positiveId(request.propuestaPilotoAntecedenteId, "El piloto"));
  add("sublineaInvestigacionId", request.sublineaInvestigacionId > 0 ? null : "La sublínea de investigación es obligatoria.");
  add("docenteAuspicia", rules.text(request.docenteAuspicia, "El docente auspiciante", 150, { required: request.tieneDocenteAuspiciante }));
  if (request.tieneDocenteAuspiciante && /\p{Nd}/u.test(request.docenteAuspicia ?? ""))
    errors.docenteAuspicia = "El nombre del docente auspiciante no puede contener números.";
  add("nombreFci", rules.text(request.nombreFci, "El nombre FCI", 200, { required: request.esProyectoFci }));
  add("titulo", rules.text(request.titulo, "El título", 250));
  if (!request.objetivoGeneral) errors.objetivoGeneral = "El objetivo general es obligatorio.";
  if (!request.objetivosEspecificos) errors.objetivosEspecificos = "Los objetivos específicos son obligatorios.";
  if (!request.alcance) errors.alcance = "El alcance es obligatorio.";
  add("documento", rules.text(request.documento, "El documento", 500, { required: false }));
  return errors;
};

export default { validate };
