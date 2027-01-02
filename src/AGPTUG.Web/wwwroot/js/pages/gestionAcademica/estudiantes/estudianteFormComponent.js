// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, renderBusyButtonHtml, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import estudianteFormValidation from "./estudianteFormValidation.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.modal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.modalElement);
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.modalElement && dom.form && (dom.fields && Object.values(dom.fields).every(Boolean)) && dom.title && dom.saveButton);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const reset = (context) => {
  context.dom.form.reset();
  context.dom.form.classList.remove("was-validated");
  clearFormValidation(context.dom.form);
  context.dom.fields.id.value = "";
  setSubmitting(context, false);
  return true;
};

const getFormData = (context) => {
  return {
    cedula: context.dom.fields.cedula.value.trim(),
    nombres: context.dom.fields.nombres.value.trim(),
    apellidos: context.dom.fields.apellidos.value.trim(),
    carreraId: Number(context.dom.fields.carrera.value),
    correoPersonal: context.dom.fields.correoPersonal.value.trim(),
    correoInstitucional: context.dom.fields.correoInstitucional.value.trim(),
    telefono: context.dom.fields.telefono.value.trim()
  };
};

const getId = (context) => {
  return Number(context.dom.fields.id.value) || null;
};

const validate = (context) => {
  const validation = estudianteFormValidation.validate(getFormData(context));
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    renderFieldState(input, validation[field]);
  });
  return Object.keys(validation).length === 0;
};

const getValidationFields = (context) => ({
  cedula: context.dom.fields.cedula,
  nombres: context.dom.fields.nombres,
  apellidos: context.dom.fields.apellidos,
  correoPersonal: context.dom.fields.correoPersonal,
  correoInstitucional: context.dom.fields.correoInstitucional,
  telefono: context.dom.fields.telefono,
  carreraId: context.dom.fields.carrera
});

const renderFieldState = (input, message) => {
  renderFieldError(input, message ?? null);
  input.classList.toggle("is-valid", !message && Boolean(input.value.trim()));
};

const sanitizeInput = (input, disallowed) => {
  const original = input.value;
  const sanitized = original.replace(disallowed, "");
  if (sanitized === original) return;
  const caret = input.selectionStart;
  input.value = sanitized;
  if (typeof caret === "number" && typeof input.setSelectionRange === "function") {
    const newCaret = original.slice(0, caret).replace(disallowed, "").length;
    input.setSelectionRange(newCaret, newCaret);
  }
};

const validateChangedField = (context, field, input, disallowed) => {
  if (disallowed) sanitizeInput(input, disallowed);
  const validation = estudianteFormValidation.validate(getFormData(context));
  renderFieldState(input, validation[field]);
  return !validation[field];
};

const setCarreras = (context, carreras) => {
  const options = carreras.map(({ id, nombre }) => ({ value: id, label: nombre }));
  return renderOptions(context.dom.fields.carrera, options, { placeholder: { label: "Selecciona una carrera" } });
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    cedula: context.dom.fields.cedula,
    nombres: context.dom.fields.nombres,
    apellidos: context.dom.fields.apellidos,
    correoPersonal: context.dom.fields.correoPersonal,
    correoInstitucional: context.dom.fields.correoInstitucional,
    telefono: context.dom.fields.telefono,
    carreraId: context.dom.fields.carrera
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const setSubmitting = (context, isSubmitting) => {
  return renderBusyButtonHtml(context.dom.saveButton, isSubmitting, getId(context) ? "Guardar cambios" : "Guardar estudiante");
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const openCreate = (context) => {
  reset(context);
  context.dom.title.textContent = "Nuevo estudiante";
  context.dom.saveButton.textContent = "Guardar estudiante";
  context.state.modal.show();
  return true;
};

const openEdit = (context, estudiante) => {
  reset(context);
  context.dom.title.textContent = "Editar estudiante";
  context.dom.saveButton.textContent = "Guardar cambios";
  context.dom.fields.id.value = estudiante.id;
  context.dom.fields.cedula.value = estudiante.cedula;
  context.dom.fields.nombres.value = estudiante.nombres;
  context.dom.fields.apellidos.value = estudiante.apellidos;
  context.dom.fields.carrera.value = estudiante.carreraId;
  context.dom.fields.correoPersonal.value = estudiante.correoPersonal ?? estudiante.correo ?? "";
  context.dom.fields.correoInstitucional.value = estudiante.correoInstitucional ?? estudiante.correo ?? "";
  context.dom.fields.telefono.value = estudiante.telefono ?? "";
  context.state.modal.show();
  return true;
};

const close = (context) => {
  context.state.modal.hide();
  return true;
};

const handleFormHiddenBsModal = async (context, ...args) => {
  try {
    const result = await reset(context, ...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initFormHiddenBsModalEvent = (context) => {
  context.dom.form.addEventListener("hidden.bs.modal", handleFormHiddenBsModal.bind(null, context));
  return true;
};

const initEvent = (context) => {
  initFormHiddenBsModalEvent(context);
  const restricted = {
    cedula: /[^0-9]/g,
    telefono: /[^0-9]/g
  };
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    input.addEventListener("input", async () => {
      try { return validateChangedField(context, field, input, restricted[field]); }
      catch (error) { return context.onError(errors.normalizeClientError(error)); }
    });
    input.addEventListener("change", async () => {
      try { return validateChangedField(context, field, input); }
      catch (error) { return context.onError(errors.normalizeClientError(error)); }
    });
  });
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  if (!initEvent(context)) {
    return null;
  }
  return context;
};

export default { init, openCreate, openEdit, getFormData, getId, validate, showServerErrors, setSubmitting, setCarreras, close, validateDom };
