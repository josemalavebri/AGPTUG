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
  context.state.modal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.modalElement);
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.form && dom.modalElement && dom.modalTitle && dom.idInput && dom.nombreInput && dom.descripcionInput && dom.saveButton);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const validateName = (context) => {
  const value = context.dom.nombreInput.value.trim();
  let message = "";
  if (!value) {
    message = "El nombre de la línea es obligatorio.";
  }
  else if (value.length > 150) {
    message = "El nombre no puede superar los 150 caracteres.";
  }
  setFieldError(context, context.dom.nombreInput, message);
  return !message;
};

const validateDescription = (context) => {
  const message = context.dom.descripcionInput.value.length > 500 ? "La descripción no puede superar los 500 caracteres." : "";
  setFieldError(context, context.dom.descripcionInput, message);
  return !message;
};

const reset = (context) => {
  context.dom.form.reset();
  context.dom.idInput.value = "";
  clearValidation(context);
  return true;
};

const getFormData = (context) => {
  return ({
    id: Number(context.dom.idInput.value) || null,
    request: {
      nombre: context.dom.nombreInput.value.trim(),
      descripcion: context.dom.descripcionInput.value.trim() || null
    }
  });
};

const clearValidation = (context) => {
  context.dom.form?.querySelectorAll(".is-invalid").forEach((input) => {
    input.classList.remove("is-invalid");
  });
  context.dom.form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
  return true;
};

const setFieldError = (context, input, message) => {
  input.classList.toggle("is-invalid", Boolean(message));
  const feedback = input.nextElementSibling;
  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = message ?? "";
  }
  return true;
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    nombre: context.dom.nombreInput,
    descripcion: context.dom.descripcionInput
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const setLoading = (context, loading) => {
  context.dom.saveButton.disabled = loading;
  context.dom.saveButton.textContent = loading ? "Guardando..." : "Guardar";
  return true;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const openCreate = (context) => {
  reset(context);
  context.dom.modalTitle.textContent = "Nueva línea";
  context.state.modal.show();
  return true;
};

const openEdit = (context, linea) => {
  reset(context);
  context.dom.idInput.value = linea.id;
  context.dom.nombreInput.value = linea.nombre ?? "";
  context.dom.descripcionInput.value = linea.descripcion ?? "";
  context.dom.modalTitle.textContent = "Editar línea";
  context.state.modal.show();
  return true;
};

const close = (context) => {
  return context.state.modal.hide();
};

const handleNombreInput = async (context, ...args) => {
  try {
    return await validateName(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleDescripcionInput = async (context, ...args) => {
  try {
    return await validateDescription(context, ...args);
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
    if (!validateName(context) || !validateDescription(context))
      return false;
    return await onSubmit?.(getFormData(context));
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

const initEvents = (context, onSubmit) => {
  if (!context.dom.form)
    return false;
  initNombreInputEvent(context);
  initNombreInputChangeEvent(context);
  initDescripcionInputEvent(context);
  initDescripcionInputChangeEvent(context);
  initFormSubmitEvent(context, onSubmit);
  return true;
};

const initNombreInputEvent = (context) => {
  context.dom.nombreInput.addEventListener("input", handleNombreInput.bind(null, context));
  return true;
};

const initNombreInputChangeEvent = (context) => {
  context.dom.nombreInput.addEventListener("change", handleNombreInput.bind(null, context));
  return true;
};

const initDescripcionInputEvent = (context) => {
  context.dom.descripcionInput.addEventListener("input", handleDescripcionInput.bind(null, context));
  return true;
};

const initDescripcionInputChangeEvent = (context) => {
  context.dom.descripcionInput.addEventListener("change", handleDescripcionInput.bind(null, context));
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

export default { init, initEvents, openCreate, openEdit, close, setLoading, showServerErrors, validateDom };
