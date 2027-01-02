import { renderOptions, getSelectedNumericValues, renderFieldError } from "../../../components/ui/forms/formControls.js";
import perfilDocenteFormValidation from "../perfilesDocentes/perfilDocenteFormValidation.js";
import errors from "../../../infrastructure/errors.js";

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const validateDom = (dom) => Boolean(dom?.toggle && dom.fields &&
  dom.tituloTercerNivelInput && dom.tituloCuartoNivelInput &&
  dom.tipoTrabajoSelect && dom.areasConocimientoSelect);

const init = (dom, _dependencies, onError, loadCatalogs) => {
  if (!validateDom(dom) || typeof onError !== "function") {
    return null;
  }
  const context = { dom, onError, state: { catalogsLoaded: false } };
  initEvents(context, loadCatalogs);
  return context;
};

// ======================================================
// DATOS Y VALIDACIÓN
// ======================================================

const getValidationFields = (context) => ({
  "perfilDocente": context.dom.toggle,
  "perfilDocente.tituloTercerNivel": context.dom.tituloTercerNivelInput,
  "perfilDocente.tituloCuartoNivel": context.dom.tituloCuartoNivelInput,
  "perfilDocente.tipoTrabajoTitulacionId": context.dom.tipoTrabajoSelect,
  "perfilDocente.areasConocimientoIds": context.dom.areasConocimientoSelect
});

const getData = (context) => {
  if (!context.dom.toggle.checked) {
    return null;
  }
  return {
    tituloTercerNivel: context.dom.tituloTercerNivelInput.value.trim(),
    tituloCuartoNivel: context.dom.tituloCuartoNivelInput.value.trim() || null,
    tipoTrabajoTitulacionId: Number(context.dom.tipoTrabajoSelect.value),
    areasConocimientoIds: getSelectedNumericValues(context.dom.areasConocimientoSelect)
  };
};

const renderFieldState = (input, message) => {
  const sibling = input.nextElementSibling;
  const feedback = sibling?.classList.contains("form-text") ? sibling.nextElementSibling : sibling;
  renderFieldError(input, message ?? null, feedback);
  input.classList.toggle("is-valid", !message && Boolean(input.multiple
    ? input.selectedOptions.length : input.value.trim()));
};

const validate = (context) => {
  const request = getData(context);
  if (!request)
    return true;
  const validation = perfilDocenteFormValidation.validate(request, { requirePersona: false });
  for (const [field, input] of Object.entries(getValidationFields(context))) {
    if (field === "perfilDocente") continue;
    renderFieldState(input, validation[field.split(".")[1]]);
  }
  return Object.keys(validation).length === 0;
};

// ======================================================
// RENDERIZADO Y EVENTOS
// ======================================================

const renderCatalogs = (context, tipos, areas) => {
  if (!Array.isArray(tipos) || !Array.isArray(areas))
    throw errors.createClientError(new Error("Los catálogos del perfil docente no son válidos."));
  renderOptions(context.dom.tipoTrabajoSelect,
    tipos.map(({ id, nombre }) => ({ value: Number(id), label: nombre })),
    { placeholder: { label: "Seleccione un tipo", disabled: true, selected: true } });
  renderOptions(context.dom.areasConocimientoSelect,
    areas.map(({ id, nombre }) => ({ value: Number(id), label: nombre })));
  context.state.catalogsLoaded = true;
};

const renderEnabled = (context) => {
  const enabled = context.dom.toggle.checked;
  context.dom.fields.classList.toggle("d-none", !enabled);
  context.dom.toggle.setAttribute("aria-expanded", String(enabled));
  context.dom.fields.querySelectorAll("input,select").forEach(input => {
    input.disabled = !enabled;
    if (!enabled) {
      const sibling = input.nextElementSibling;
      const feedback = sibling?.classList.contains("form-text") ? sibling.nextElementSibling : sibling;
      renderFieldError(input, null, feedback);
      input.classList.remove("is-valid");
    }
  });
};

const handleToggle = async (context, loadCatalogs) => {
  renderEnabled(context);
  if (!context.dom.toggle.checked || context.state.catalogsLoaded)
    return true;
  try {
    await loadCatalogs();
    return true;
  }
  catch (error) {
    context.dom.toggle.checked = false;
    renderEnabled(context);
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleInput = (context, field, input) => {
  if (!context.dom.toggle.checked)
    return true;
  try {
    const validation = perfilDocenteFormValidation.validate(getData(context), { requirePersona: false });
    renderFieldState(input, validation[field]);
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const initEvents = (context, loadCatalogs) => {
  context.dom.toggle.addEventListener("change", handleToggle.bind(null, context, loadCatalogs));
  for (const [path, input] of Object.entries(getValidationFields(context))) {
    if (path === "perfilDocente") continue;
    const field = path.split(".")[1];
    input.addEventListener("change", handleInput.bind(null, context, field, input));
    if (field !== "areasConocimientoIds")
      input.addEventListener("input", handleInput.bind(null, context, field, input));
  }
  return true;
};

export default { init, validateDom, getData, getValidationFields, renderCatalogs, validate };
