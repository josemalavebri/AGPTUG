// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, getSelectedNumericValues, renderBusyButtonHtml, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import perfilDocenteFormValidation from "./perfilDocenteFormValidation.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.defaultButtonHtml = context.dom.saveButton?.innerHTML;
  context.state.personasDisponibles = [];
  context.state.personaId = 0;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.personaSeleccionada && dom.tituloTercerNivelInput && dom.tituloCuartoNivelInput && dom.tipoTrabajoSelect && dom.perfilDocenteIdInput && dom.areasConocimientoSelect && dom.saveButton && dom.form);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSelectedAreaIds = (context) => {
  return getSelectedNumericValues(context.dom.areasConocimientoSelect);
};

const validateAreas = (context) => {
  const error = getValidation(context).areasConocimientoIds;
  renderFieldState(context, "areasConocimientoIds", error);
  return !error;
};

const validate = (context) => {
  const validation = getValidation(context);
  Object.keys(getValidationFields(context)).forEach((field) => {
    renderFieldState(context, field, validation[field]);
  });
  return Object.keys(validation).length === 0;
};

const getValidation = (context) => perfilDocenteFormValidation.validate(getData(context), {
  requirePersona: !context.dom.perfilDocenteIdInput.value
});

const getValidationFields = (context) => ({
  personaId: context.dom.personaSeleccionada,
  tituloTercerNivel: context.dom.tituloTercerNivelInput,
  tituloCuartoNivel: context.dom.tituloCuartoNivelInput,
  tipoTrabajoTitulacionId: context.dom.tipoTrabajoSelect,
  areasConocimientoIds: context.dom.areasConocimientoSelect
});

const renderFieldState = (context, field, message) => {
  const input = getValidationFields(context)[field];
  if (!input || input.disabled) return;
  const feedback = field === "personaId"
    ? input.parentElement.querySelector("#personaSeleccionadaError")
    : input.nextElementSibling;
  renderFieldError(input, message ?? null, feedback);
  const hasValue = field === "areasConocimientoIds"
    ? getSelectedAreaIds(context).length > 0
    : Boolean(input.value.trim());
  input.classList.toggle("is-valid", !message && hasValue);
};

const getData = (context) => {
  return ({
    personaId: context.state.personaId,
    tituloTercerNivel: context.dom.tituloTercerNivelInput.value.trim(),
    tituloCuartoNivel: context.dom.tituloCuartoNivelInput.value.trim() || null,
    tipoTrabajoTitulacionId: Number(context.dom.tipoTrabajoSelect.value),
    areasConocimientoIds: getSelectedAreaIds(context)
  });
};

const reset = (context) => {
  context.dom.form?.reset();
  setPersona(context, null);
  if (context.dom.perfilDocenteIdInput) {
    context.dom.perfilDocenteIdInput.value = "";
  }
  if (context.dom.areasConocimientoSelect) {
    Array.from(context.dom.areasConocimientoSelect.options).forEach((option) => {
      option.selected = false;
    });
  }
  clearFormValidation(context.dom.form);
  return true;
};

const setData = (context, perfil) => {
  if (!perfil)
    return;
  if (context.dom.perfilDocenteIdInput) {
    context.dom.perfilDocenteIdInput.value = perfil.id ?? "";
  }
  if (context.dom.tituloTercerNivelInput) {
    context.dom.tituloTercerNivelInput.value = perfil.tituloTercerNivel?.trim().toLowerCase() === "pendiente de completar"
      ? "" : perfil.tituloTercerNivel ?? "";
  }
  if (context.dom.tituloCuartoNivelInput) {
    context.dom.tituloCuartoNivelInput.value = perfil.tituloCuartoNivel ?? "";
  }
  if (context.dom.tipoTrabajoSelect) {
    context.dom.tipoTrabajoSelect.value = perfil.tipoTrabajoTitulacionId?.toString() ?? "";
  }
  renderAreasConocimiento(context, Array.from(context.dom.areasConocimientoSelect.options).map((option) => ({
    id: Number(option.value),
    nombre: option.textContent
  })), perfil.areasConocimientoIds ?? []);
  setPersona(context, { ...perfil, id: perfil.personaId });
  clearFormValidation(context.dom.form);
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    personaId: context.dom.personaSeleccionada,
    tituloTercerNivel: context.dom.tituloTercerNivelInput,
    tituloCuartoNivel: context.dom.tituloCuartoNivelInput,
    tipoTrabajoTitulacionId: context.dom.tipoTrabajoSelect,
    areasConocimientoIds: context.dom.areasConocimientoSelect
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const setPersona = (context, persona) => {
  context.state.personaId = Number(persona?.id ?? 0);
  const input = context.dom.personaSeleccionada;
  input.value = persona ? `${persona.nombres} ${persona.apellidos} - ${persona.cedula}` : "";
  input.dispatchEvent(new Event("change", { bubbles: true }));
  renderCreateMode(context);
};

const renderCreateMode = (context) => {
  if (!context.dom.perfilInactivoNotice)
    return;
  const personaId = context.state.personaId;
  context.dom.perfilInactivoNotice.classList.toggle("d-none", !hasInactiveProfile(context, personaId));
  context.dom.perfilInactivoNotice.textContent =
    "Esta persona ya tiene un perfil docente inactivo. Abre el selector de usuarios y elige «Reactivar perfil».";
};

const hasInactiveProfile = (context, personaId) => context.state.personasDisponibles.some((persona) =>
  Number(persona.id) === personaId && persona.tienePerfilInactivo === true);

const renderTiposTrabajo = (context, tipos = []) => {
  const options = tipos.map(({ id, nombre }) => ({ value: id, label: nombre }));
  return renderOptions(context.dom.tipoTrabajoSelect, options, { placeholder: { label: "Seleccione un tipo de trabajo", disabled: true, selected: true } });
};

const renderAreasConocimiento = (context, areas = [], selectedIds = []) => {
  const options = areas.map(({ id, nombre }) => ({ value: Number(id), label: nombre }));
  return renderOptions(context.dom.areasConocimientoSelect, options, { selectedIds });
};

const setLoading = (context, loading) => {
  return renderBusyButtonHtml(context.dom.saveButton, loading, context.state.defaultButtonHtml);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const loadCatalogs = async (context, { personas = false } = {}) => {
  const [tipos, areas] = await Promise.all([
    context.dependencies.perfilDocenteService.getTiposTrabajoTitulacion(),
    context.dependencies.perfilDocenteService.getAreasConocimiento(),
  ]);
  renderTiposTrabajo(context, tipos);
  renderAreasConocimiento(context, areas);
  if (personas) {
    context.state.personasDisponibles = await context.dependencies.perfilDocenteService.getPersonasDisponibles();
  }
  return { success: true };
};

const handleInput = async (context, field) => {
  try {
    const message = getValidation(context)[field];
    renderFieldState(context, field, message);
    return !message;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleAreasConocimientoSelectChange = async (context, ...args) => {
  try {
    const result = await validateAreas(context, ...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleFormSubmit = async (context, onSubmit, event) => {
  if (context.state.pendingSubmissions.has("handleFormSubmit")) {
    event.preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormSubmit");
  try {
    event.preventDefault();
    const request = getData(context);
    if (context.dom.perfilInactivoNotice && hasInactiveProfile(context, request.personaId)) {
      renderFieldState(context, "personaId", "Elige «Reactivar perfil» en el selector de usuarios.");
      return false;
    }
    if (!validate(context))
      return false;
    const result = await onSubmit?.(request);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
  finally {
    context.state.pendingSubmissions.delete("handleFormSubmit");
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initLiveValidationEvents = (context) => {
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    if (field === "areasConocimientoIds") return;
    initInputEvent(context, field, input);
    initInputChangeEvent(context, field, input);
  });
  initAreasConocimientoSelectChangeEvent(context);
  return true;
};

const initEvents = (context, onSubmit) => {
  if (!context.dom.form)
    return false;
  initLiveValidationEvents(context);
  initFormSubmitEvent(context, onSubmit);
  return true;
};

const initInputEvent = (context, field, input) => {
  input?.addEventListener("input", handleInput.bind(null, context, field));
  return true;
};

const initInputChangeEvent = (context, field, input) => {
  input?.addEventListener("change", handleInput.bind(null, context, field));
  return true;
};

const initAreasConocimientoSelectChangeEvent = (context) => {
  context.dom.areasConocimientoSelect?.addEventListener("change", handleAreasConocimientoSelectChange.bind(null, context));
  return true;
};

const initFormSubmitEvent = (context, onSubmit) => {
  context.dom.form.addEventListener("submit", handleFormSubmit.bind(null, context, onSubmit));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, onSubmit) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  initEvents(context, onSubmit);
  return context;
};

export default { init, loadCatalogs, getData, setData, setPersona, renderTiposTrabajo, renderAreasConocimiento, setLoading, reset, validate, showServerErrors, validateDom };
