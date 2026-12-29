import rules from "../../../components/ui/forms/commonValidationRules.js";

const validate = (request, { requirePersona = true } = {}) => {
  const errors = {};
  const add = (field, message) => {
    if (message) errors[field] = message;
  };
  if (requirePersona)
    add("personaId", rules.positiveId(request.personaId, "La persona"));
  add("tituloTercerNivel", rules.text(request.tituloTercerNivel, "El título de tercer nivel", 200));
  if (request.tituloTercerNivel?.trim().toLowerCase() === "pendiente de completar")
    errors.tituloTercerNivel = "Debe ingresar el título de tercer nivel.";
  add("tituloCuartoNivel", rules.text(request.tituloCuartoNivel, "El título de cuarto nivel", 200, { required: false }));
  add("tipoTrabajoTitulacionId", rules.positiveId(request.tipoTrabajoTitulacionId, "El tipo de trabajo de titulación"));
  add("areasConocimientoIds", rules.positiveDistinctIds(request.areasConocimientoIds, "área de conocimiento", "áreas de conocimiento"));
  return errors;
};

export default { validate };
