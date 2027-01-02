// ======================================================
// IMPORTACIONES
// ======================================================

import {
  renderOptions,
  renderBusyButtonHtml,
  renderFieldError,
  clearFormValidation,
} from "../../../components/ui/forms/formControls.js";
import propuestaFormValidation from "./propuestaFormValidation.js";
import estudianteSelectorModal from "./estudianteSelectorModal.js";
import pilotoSelectorModal from "./pilotoSelectorModal.js";
import errors from "../../../infrastructure/errors.js";

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.documento = null;
  context.state.sublineas = [];
  context.state.pilotReadonly = false;
  context.state.defaultButtonHtml = context.dom.saveButton.innerHTML;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return (
    Boolean(
      dom &&
      dom.estudiante1 &&
      dom.tieneDocenteAuspiciante &&
      dom.esProyectoFci &&
      dom.form &&
      dom.estudiante2 &&
      dom.lineaInvestigacion &&
      dom.sublineaInvestigacion &&
      dom.propuestaTitulo &&
      dom.objetivoGeneral &&
      dom.objetivosEspecificos &&
      dom.alcance &&
      dom.docenteAuspicia &&
      dom.nombreFci &&
      dom.esPiloto &&
      dom.pilotoAnterior &&
      dom.pilotoAntecedenteGroup &&
      dom.buscarPilotoButton &&
      dom.quitarPilotoButton &&
      dom.quitarEstudiante2Button &&
      dom.saveButton,
    ) &&
    estudianteSelectorModal.validateDom(
      dom.components.estudianteSelectorModal,
    ) &&
    pilotoSelectorModal.validateDom(dom.components.pilotoSelectorModal)
  );
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSelectValue = (context, select) => {
  return select?.value ? Number(select.value) : null;
};

const getSelectionId = (input) => Number(input.dataset.selectionId) || null;

const setSelection = (input, id, label = "") => {
  input.dataset.selectionId = id == null ? "" : String(id);
  input.value = label;
};

const resetSelections = (context) => {
  setSelection(context.dom.estudiante1, null);
  setSelection(context.dom.estudiante2, null);
  setSelection(context.dom.pilotoAnterior, null);
};

const populateSelect = (select, items, placeholder) => {
  const options = items.map(({ id, nombre }) => ({ value: id, label: nombre }));
  return renderOptions(select, options, {
    placeholder: { label: placeholder },
  });
};

const validate = (context) => {
  updateConditionalFields(context);
  const validation = propuestaFormValidation.validate(getFormData(context));
  renderFieldState(context, "lineaInvestigacion", context.dom.lineaInvestigacion,
    context.dom.lineaInvestigacion.value ? null : "Seleccione una línea de investigación.");
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    const message = field === "estudiante2" && getSelectionId(input) && getSelectionId(input) === getSelectionId(context.dom.estudiante1)
      ? "No se permiten estudiantes duplicados."
      : validation[field];
    renderFieldState(context, field, input, message);
  });
  return Boolean(context.dom.lineaInvestigacion.value) && Object.keys(validation).length === 0;
};

const getValidationFields = (context) => ({
  estudiantesIds: context.dom.estudiante1,
  estudiante2: context.dom.estudiante2,
  propuestaPilotoAntecedenteId: context.dom.pilotoAnterior,
  sublineaInvestigacionId: context.dom.sublineaInvestigacion,
  docenteAuspicia: context.dom.docenteAuspicia,
  nombreFci: context.dom.nombreFci,
  titulo: context.dom.propuestaTitulo,
  objetivoGeneral: context.dom.objetivoGeneral,
  objetivosEspecificos: context.dom.objetivosEspecificos,
  alcance: context.dom.alcance
});

const renderFieldState = (context, field, input, message) => {
  if (!input || input.disabled) {
    input?.classList.remove("is-valid", "is-invalid");
    return;
  }
  const feedback = field === "estudiantesIds" || field === "estudiante2" || field === "propuestaPilotoAntecedenteId"
    ? field === "propuestaPilotoAntecedenteId"
      ? input.parentElement?.nextElementSibling?.nextElementSibling
      : input.parentElement?.nextElementSibling
    : input.nextElementSibling;
  renderFieldError(input, message ?? null, feedback);
  if (field === "estudiantesIds" || field === "estudiante2" || field === "propuestaPilotoAntecedenteId")
    feedback?.classList.toggle("d-block", Boolean(message));
  input.classList.toggle("is-valid", !message && Boolean(input.value.trim()));
};

const validateChangedField = (context, field) => {
  const validation = propuestaFormValidation.validate(getFormData(context));
  const fields = getValidationFields(context);
  if (field === "estudiante2") {
    renderFieldState(context, field, fields.estudiante2, validation.estudiantesIds && fields.estudiante2.value ? validation.estudiantesIds : null);
    renderFieldState(context, "estudiantesIds", fields.estudiantesIds, validation.estudiantesIds);
  } else {
    renderFieldState(context, field, fields[field], validation[field]);
  }
  return !validation[field];
};

const removeDocenteDigits = (input) => {
  const value = input.value;
  const cleaned = value.replace(/\p{Nd}/gu, "");
  if (cleaned === value) return;
  const cursor = input.selectionStart;
  input.value = cleaned;
  if (cursor !== null && cursor !== undefined && input.setSelectionRange) {
    const position = value.slice(0, cursor).replace(/\p{Nd}/gu, "").length;
    input.setSelectionRange(position, position);
  }
};

const getFormData = (context) => {
  const estudiantesIds = [
    getSelectionId(context.dom.estudiante1),
    getSelectionId(context.dom.estudiante2),
  ].filter((id) => id !== null);
  return {
    estudiantesIds,
    esPiloto: context.dom.esPiloto.checked,
    propuestaPilotoAntecedenteId: context.dom.esPiloto.checked
      ? null
      : getSelectionId(context.dom.pilotoAnterior),
    sublineaInvestigacionId: getSelectValue(
      context,
      context.dom.sublineaInvestigacion,
    ),
    tieneDocenteAuspiciante: context.dom.tieneDocenteAuspiciante.checked,
    docenteAuspicia: context.dom.tieneDocenteAuspiciante.checked
      ? context.dom.docenteAuspicia.value.trim()
      : "",
    esProyectoFci: context.dom.esProyectoFci.checked,
    nombreFci: context.dom.esProyectoFci.checked
      ? context.dom.nombreFci.value.trim()
      : null,
    titulo: context.dom.propuestaTitulo.value.trim(),
    objetivoGeneral: context.dom.objetivoGeneral.value.trim(),
    objetivosEspecificos: context.dom.objetivosEspecificos.value.trim(),
    alcance: context.dom.alcance.value.trim(),
    documento: context.state.documento,
  };
};

const reset = (context) => {
  context.state.documento = null;
  context.dom.form.reset();
  resetSelections(context);
  context.dom.form.classList.remove("was-validated");
  clearFormValidation(context.dom.form);
  context.dom.form.querySelectorAll(".invalid-feedback.d-block").forEach((feedback) => feedback.classList.remove("d-block"));
  setSubmitting(context, false);
  estudianteSelectorModal.reset(context.components.estudianteSelector);
  pilotoSelectorModal.reset(context.components.pilotoSelector);
  updateConditionalFields(context);
  updateSublineas(context);
  return true;
};

const updateSublineas = (context) => {
  const lineaId = Number(context.dom.lineaInvestigacion.value);
  populateSelect(
    context.dom.sublineaInvestigacion,
    context.state.sublineas.filter((sublinea) => sublinea.lineaInvestigacionId === lineaId),
    lineaId ? "Seleccione una sublínea" : "Seleccione primero una línea",
  );
  context.dom.sublineaInvestigacion.value = "";
  context.dom.sublineaInvestigacion.disabled = !lineaId;
  context.dom.sublineaInvestigacion.classList.remove("is-valid", "is-invalid");
  return true;
};

const setLineasYSublineas = (context, lineas = [], sublineas = []) => {
  context.state.sublineas = sublineas;
  populateSelect(context.dom.lineaInvestigacion, lineas, "Seleccione una línea");
  updateSublineas(context);
  return true;
};

const setStudent = (input, estudiante) => {
  const label = estudiante
    ? `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""} - ${estudiante.cedula ?? ""}`.trim()
    : "";
  setSelection(input, estudiante?.id, label);
};

const setData = (context, propuesta, pilotoAntecedente, estudiantes) => {
  const version =
    propuesta.versionActual ??
    propuesta.versiones?.find((item) => item.esActual) ??
    propuesta;
  setStudent(context.dom.estudiante1, estudiantes[0]);
  setStudent(context.dom.estudiante2, estudiantes[1]);
  const sublinea = context.state.sublineas.find((item) => item.id === version.sublineaInvestigacionId);
  context.dom.lineaInvestigacion.value = String(sublinea?.lineaInvestigacionId ?? "");
  updateSublineas(context);
  context.dom.sublineaInvestigacion.value = String(version.sublineaInvestigacionId ?? "");
  context.dom.propuestaTitulo.value = version.titulo ?? "";
  context.dom.objetivoGeneral.value = version.objetivoGeneral ?? "";
  context.dom.objetivosEspecificos.value = version.objetivosEspecificos ?? "";
  context.dom.alcance.value = version.alcance ?? "";
  context.dom.tieneDocenteAuspiciante.checked = Boolean(
    version.tieneDocenteAuspiciante,
  );
  context.dom.docenteAuspicia.value = version.docenteAuspicia ?? "";
  context.dom.esProyectoFci.checked = Boolean(version.esProyectoFci);
  context.dom.nombreFci.value = version.nombreFci ?? "";
  context.dom.esPiloto.checked = propuesta.esPiloto === true;
  setSelection(context.dom.pilotoAnterior, pilotoAntecedente?.id,
    pilotoAntecedente ? pilotoAntecedente.titulo || `Piloto #${pilotoAntecedente.id}` : "");
  context.state.documento = version.documento ?? propuesta.documento ?? null;
  updateConditionalFields(context);
  return true;
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    estudiantesIds: context.dom.estudiante1,
    esPiloto: context.dom.esPiloto,
    propuestaPilotoAntecedenteId: context.dom.pilotoAnterior,
    sublineaInvestigacionId: context.dom.sublineaInvestigacion,
    docenteAuspicia: context.dom.docenteAuspicia,
    nombreFci: context.dom.nombreFci,
    titulo: context.dom.propuestaTitulo,
    objetivoGeneral: context.dom.objetivoGeneral,
    objetivosEspecificos: context.dom.objetivosEspecificos,
    alcance: context.dom.alcance,
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const setSubmitting = (context, isSubmitting) => {
  return renderBusyButtonHtml(
    context.dom.saveButton,
    isSubmitting,
    context.state.defaultButtonHtml,
    `<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Guardando...`,
  );
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const updateConditionalFields = (context) => {
  const hasSponsor = context.dom.tieneDocenteAuspiciante.checked;
  const isFciProject = context.dom.esProyectoFci.checked;
  context.dom.docenteAuspicianteGroup?.classList.toggle("d-none", !hasSponsor);
  context.dom.docenteAuspicia.required = hasSponsor;
  if (!hasSponsor) {
    context.dom.docenteAuspicia.value = "";
    context.dom.docenteAuspicia.classList.remove("is-valid", "is-invalid");
  }
  context.dom.nombreFciGroup?.classList.toggle("d-none", !isFciProject);
  context.dom.nombreFci.required = isFciProject;
  if (!isFciProject) {
    context.dom.nombreFci.value = "";
    context.dom.nombreFci.classList.remove("is-valid", "is-invalid");
  }
  const isPilot = context.dom.esPiloto.checked;
  if (isPilot) setSelection(context.dom.pilotoAnterior, null);
  context.dom.quitarEstudiante2Button.disabled = !getSelectionId(context.dom.estudiante2);
  context.dom.pilotoAnterior.disabled = isPilot || context.state.pilotReadonly;
  if (context.dom.pilotoAnterior.disabled) {
    context.dom.pilotoAnterior.classList.remove("is-valid", "is-invalid");
    const feedback = context.dom.pilotoAnterior.parentElement?.nextElementSibling?.nextElementSibling;
    feedback?.classList.remove("d-block");
    if (feedback) feedback.textContent = "";
  }
  context.dom.buscarPilotoButton.disabled =
    isPilot || context.state.pilotReadonly;
  context.dom.quitarPilotoButton.disabled = context.dom.pilotoAnterior.disabled || !getSelectionId(context.dom.pilotoAnterior);
  context.dom.pilotoAntecedenteGroup.classList.toggle("opacity-50", isPilot);
  return true;
};

const setPilotReadonly = (context) => {
  context.state.pilotReadonly = true;
  context.dom.esPiloto.disabled = true;
  updateConditionalFields(context);
  return true;
};

const handleStudentSelection = (context, { select, estudiante }) => {
  const other = select === context.dom.estudiante1 ? context.dom.estudiante2 : context.dom.estudiante1;
  if (getSelectionId(other) === Number(estudiante.id)) return false;
  setStudent(select, estudiante);
  updateConditionalFields(context);
  select.dispatchEvent(new Event("change", { bubbles: true }));
  return true;
};

const handlePilotoSelection = (context, piloto) => {
  setSelection(context.dom.pilotoAnterior, piloto.id, piloto.titulo);
  updateConditionalFields(context);
  context.dom.pilotoAnterior.dispatchEvent(new Event("change", { bubbles: true }));
  return true;
};

const clearSelection = (context, input) => {
  setSelection(input, null);
  updateConditionalFields(context);
  input.dispatchEvent(new Event("change", { bubbles: true }));
};

const handleTieneDocenteAuspicianteChange = async (context, ...args) => {
  try {
    updateConditionalFields(context, ...args);
    if (context.dom.tieneDocenteAuspiciante.checked)
      validateChangedField(context, "docenteAuspicia");
    if (context.dom.esProyectoFci.checked)
      validateChangedField(context, "nombreFci");
    return true;
  } catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleResetFormFields = async (context) => {
  try {
    resetSelections(context);
    estudianteSelectorModal.reset(context.components.estudianteSelector);
    pilotoSelectorModal.reset(context.components.pilotoSelector);
    updateConditionalFields(context);
    updateSublineas(context);
    context.dom.form.classList.remove("was-validated");
    clearFormValidation(context.dom.form);
    context.dom.form.querySelectorAll(".invalid-feedback.d-block").forEach((feedback) => feedback.classList.remove("d-block"));
    return true;
  } catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleFormReset = async (context) => {
  try {
    requestAnimationFrame(handleResetFormFields.bind(null, context));
    return true;
  } catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  context.dom.lineaInvestigacion.addEventListener("change", () => {
    updateSublineas(context);
    renderFieldState(context, "lineaInvestigacion", context.dom.lineaInvestigacion,
      context.dom.lineaInvestigacion.value ? null : "Seleccione una línea de investigación.");
  });
  context.dom.quitarEstudiante2Button.addEventListener("click", clearSelection.bind(null, context, context.dom.estudiante2));
  context.dom.quitarPilotoButton.addEventListener("click", clearSelection.bind(null, context, context.dom.pilotoAnterior));
  initTieneDocenteAuspicianteChangeEvent(context);
  initEsPilotoChangeEvent(context);
  initEsProyectoFciChangeEvent(context);
  initFormResetEvent(context);
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    for (const eventName of ["input", "change"]) {
      input.addEventListener(eventName, async () => {
        try {
          if (field === "docenteAuspicia") removeDocenteDigits(input);
          return validateChangedField(context, field);
        }
        catch (error) { return context.onError(errors.normalizeClientError(error)); }
      });
    }
  });
  return true;
};

const initEsPilotoChangeEvent = (context) => {
  context.dom.esPiloto.addEventListener(
    "change",
    handleTieneDocenteAuspicianteChange.bind(null, context),
  );
  return true;
};

const initTieneDocenteAuspicianteChangeEvent = (context) => {
  context.dom.tieneDocenteAuspiciante?.addEventListener(
    "change",
    handleTieneDocenteAuspicianteChange.bind(null, context),
  );
  return true;
};

const initEsProyectoFciChangeEvent = (context) => {
  context.dom.esProyectoFci?.addEventListener(
    "change",
    handleTieneDocenteAuspicianteChange.bind(null, context),
  );
  return true;
};

const initFormResetEvent = (context) => {
  context.dom.form.addEventListener(
    "reset",
    handleFormReset.bind(null, context),
  );
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.estudianteSelector = estudianteSelectorModal.init(
    context.dom.components.estudianteSelectorModal,
    context.dependencies,
    context.onError,
    {
      onSelect: handleStudentSelection.bind(null, context),
    },
  );
  if (!context.components.estudianteSelector) return false;
  context.components.pilotoSelector = pilotoSelectorModal.init(
    context.dom.components.pilotoSelectorModal,
    context.dependencies,
    context.onError,
    {
      onSelect: handlePilotoSelection.bind(null, context),
    },
  );
  if (!context.components.pilotoSelector) return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeComponent = (context) => {
  if (!context.dom.form) {
    return null;
  }
  initEvents(context);
  updateConditionalFields(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom)) return null;
  if (typeof onError !== "function") return null;
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  if (!initComponents(context)) return null;
  if (!initializeComponent(context)) return null;
  return context;
};

export default {
  init,
  reset,
  validate,
  showServerErrors,
  getFormData,
  setData,
  setPilotReadonly,
  setLineasYSublineas,
  setSubmitting,
  validateDom,
};
