// ======================================================
// IMPORTACIONES
// ======================================================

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
  context.state.validationRules = {
    persona: {
      input: context.dom.personaSelect,
      validate: (value) => Number.isInteger(Number(value)) && Number(value) > 0 ? null : "Debe seleccionar una persona."
    },
    tituloTercerNivel: {
      input: context.dom.tituloTercerNivelInput,
      validate: (value) => {
        if (!value)
          return "El título de tercer nivel es obligatorio.";
        if (value.length > 200) {
          return "El título de tercer nivel no puede superar los 200 caracteres.";
        }
        return null;
      }
    },
    tipoTrabajo: {
      input: context.dom.tipoTrabajoSelect,
      validate: (value) => Number.isInteger(Number(value)) && Number(value) > 0 ? null : "Debe seleccionar un tipo de trabajo de titulación."
    }
  };
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.personaSelect && dom.tituloTercerNivelInput && dom.tituloCuartoNivelInput && dom.tipoTrabajoSelect && dom.perfilDocenteIdInput && dom.areasConocimientoSelect && dom.saveButton && dom.form);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const validateField = (context, input, validate) => {
  if (!input)
    return false;
  const error = validate(input.value.trim());
  setFieldValidation(context, input, error);
  return !error;
};

const getSelectedAreaIds = (context) => {
  return Array.from(context.dom.areasConocimientoSelect?.selectedOptions ?? []).map((option) => Number(option.value));
};

const validateAreas = (context) => {
  const ids = getSelectedAreaIds(context);
  let error = null;
  if (ids.length === 0) {
    error = "Debe seleccionar al menos un área de conocimiento.";
  }
  else if (ids.some((id) => !Number.isInteger(id) || id <= 0)) {
    error = "Los identificadores de las áreas no son válidos.";
  }
  else if (new Set(ids).size !== ids.length) {
    error = "No se permiten áreas duplicadas.";
  }
  setFieldValidation(context, context.dom.areasConocimientoSelect, error);
  return !error;
};

const validate = (context) => {
  let isValid = true;
  Object.values(context.state.validationRules).forEach((rule) => {
    if (!validateField(context, rule.input, rule.validate)) {
      isValid = false;
    }
  });
  if (!validateAreas(context)) {
    isValid = false;
  }
  return isValid;
};

const getData = (context) => {
  return ({
    personaId: Number(context.dom.personaSelect.value),
    tituloTercerNivel: context.dom.tituloTercerNivelInput.value.trim(),
    tituloCuartoNivel: context.dom.tituloCuartoNivelInput.value.trim() || null,
    tipoTrabajoTitulacionId: Number(context.dom.tipoTrabajoSelect.value),
    areasConocimientoIds: getSelectedAreaIds(context)
  });
};

const reset = (context) => {
  context.dom.form?.reset();
  if (context.dom.perfilDocenteIdInput) {
    context.dom.perfilDocenteIdInput.value = "";
  }
  if (context.dom.areasConocimientoSelect) {
    Array.from(context.dom.areasConocimientoSelect.options).forEach((option) => {
      option.selected = false;
    });
  }
  clearValidation(context);
  return true;
};

const setFieldValidation = (context, input, error) => {
  if (!input)
    return;
  const feedback = input.nextElementSibling;
  input.classList.remove("is-valid", "is-invalid");
  if (error) {
    input.classList.add("is-invalid");
    if (feedback?.classList.contains("invalid-feedback")) {
      feedback.textContent = error;
    }
    return;
  }
  input.classList.add("is-valid");
  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = "";
  }
};

const setData = (context, perfil) => {
  if (!perfil)
    return;
  if (context.dom.perfilDocenteIdInput) {
    context.dom.perfilDocenteIdInput.value = perfil.id ?? "";
  }
  if (context.dom.tituloTercerNivelInput) {
    context.dom.tituloTercerNivelInput.value = perfil.tituloTercerNivel ?? "";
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
  if (context.dom.personaSelect) {
    context.dom.personaSelect.replaceChildren();
    const option = context.dependencies.root.createElement("option");
    option.value = Number(perfil.personaId);
    option.textContent = `${perfil.nombres} ${perfil.apellidos} - ${perfil.cedula}`;
    option.selected = true;
    context.dom.personaSelect.appendChild(option);
    context.dom.personaSelect.value = perfil.personaId.toString();
  }
  clearValidation(context);
};

const clearValidation = (context) => {
  context.dom.form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });
  context.dom.form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
  return true;
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    personaId: context.dom.personaSelect,
    tituloTercerNivel: context.dom.tituloTercerNivelInput,
    tituloCuartoNivel: context.dom.tituloCuartoNivelInput,
    tipoTrabajoTitulacionId: context.dom.tipoTrabajoSelect,
    areasConocimientoIds: context.dom.areasConocimientoSelect
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderPersonas = (context, personas = []) => {
  if (!context.dom.personaSelect)
    return;
  context.state.personasDisponibles = personas;
  context.dom.personaSelect.replaceChildren();
  const placeholder = context.dependencies.root.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Seleccione una persona";
  placeholder.disabled = true;
  placeholder.selected = true;
  context.dom.personaSelect.appendChild(placeholder);
  personas.forEach((persona) => {
    const option = context.dependencies.root.createElement("option");
    option.value = Number(persona.id);
    option.textContent = `${persona.nombres} ${persona.apellidos} - ${persona.cedula}`;
    context.dom.personaSelect.appendChild(option);
  });
};

const renderTiposTrabajo = (context, tipos = []) => {
  if (!context.dom.tipoTrabajoSelect)
    return;
  context.dom.tipoTrabajoSelect.replaceChildren();
  const placeholder = context.dependencies.root.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Seleccione un tipo de trabajo";
  placeholder.disabled = true;
  placeholder.selected = true;
  context.dom.tipoTrabajoSelect.appendChild(placeholder);
  tipos.forEach((tipo) => {
    const option = context.dependencies.root.createElement("option");
    option.value = Number(tipo.id);
    option.textContent = tipo.nombre;
    context.dom.tipoTrabajoSelect.appendChild(option);
  });
};

const renderAreasConocimiento = (context, areas = [], selectedIds = []) => {
  if (!context.dom.areasConocimientoSelect)
    return;
  context.dom.areasConocimientoSelect.replaceChildren();
  areas.forEach((area) => {
    const option = context.dependencies.root.createElement("option");
    option.value = Number(area.id);
    option.textContent = area.nombre;
    option.selected = selectedIds.includes(Number(area.id));
    context.dom.areasConocimientoSelect.appendChild(option);
  });
};

const setLoading = (context, loading) => {
  if (!context.dom.saveButton)
    return;
  context.dom.saveButton.disabled = loading;
  context.dom.saveButton.innerHTML = loading ? "<span class=\"spinner-border spinner-border-sm me-2\"></span>Guardando..." : context.state.defaultButtonHtml;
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
    const disponibles = await context.dependencies.perfilDocenteService.getPersonasDisponibles();
    renderPersonas(context, disponibles);
  }
  return { success: true };
};

const handleInput = async (context, rule) => {
  try {
    validateField(context, rule.input, rule.validate);
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleAreasConocimientoSelectChange = async (context, ...args) => {
  try {
    return await validateAreas(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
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
    if (!validate(context))
      return false;
    return await onSubmit?.(getData(context));
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
  finally {
    context.state.pendingSubmissions.delete("handleFormSubmit");
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initLiveValidationEvents = (context) => {
  Object.values(context.state.validationRules).forEach((rule) => {
    initInputEvent(context, rule);
    initInputChangeEvent(context, rule);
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

const initInputEvent = (context, rule) => {
  rule.input?.addEventListener("input", handleInput.bind(null, context, rule));
  return true;
};

const initInputChangeEvent = (context, rule) => {
  rule.input?.addEventListener("change", handleInput.bind(null, context, rule));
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

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  return context;
};

export default { init, initEvents, loadCatalogs, getData, setData, renderPersonas, renderTiposTrabajo, renderAreasConocimiento, setLoading, reset, validate, clearValidation, showServerErrors, validateDom };
