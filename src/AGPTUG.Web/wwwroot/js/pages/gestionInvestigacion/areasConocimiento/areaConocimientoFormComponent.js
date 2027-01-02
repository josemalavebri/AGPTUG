// ======================================================
// IMPORTACIONES
// ======================================================

import { renderBusyButton, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import areaConocimientoFormValidation from "./areaConocimientoFormValidation.js";
import errors from "../../../infrastructure/errors.js";

// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(
    dom.form &&
    dom.modalElement &&
    dom.modalTitle &&
    dom.idInput &&
    dom.nombreInput &&
    dom.nombreFeedback &&
    dom.descripcionInput &&
    dom.descripcionFeedback &&
    dom.saveButton,
  );
};

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createState = () => {
  return { submitting: false };
};

const createContext = (dom, dependencies, onSubmit, onError) => {
  return {
    dom,
    dependencies,
    onSubmit,
    onError,
    state: createState(),
    modal: dependencies.modalFactory.getOrCreateInstance(dom.modalElement),
  };
};

// ======================================================
// HELPERS INTERNOS
// ======================================================

const getFormData = (context) => {
  return {
    id: Number(context.dom.idInput.value) || null,
    request: {
      nombre: context.dom.nombreInput.value.trim(),
      descripcion: context.dom.descripcionInput.value.trim(),
    },
  };
};

// ======================================================
// RENDERIZADO Y VALIDACIÓN VISUAL
// ======================================================

const renderResetForm = (context) => {
  context.dom.form.reset();
  context.dom.idInput.value = "";
  clearFormValidation(context.dom.form);
};

const renderValidation = (context, field, message) => {
  const input = context.dom[field + "Input"];
  renderFieldError(input, message ?? null, context.dom[field + "Feedback"]);
  input.classList.toggle("is-valid", !message && Boolean(input.value.trim()));
};

const renderServerErrors = (context, error) => {
  return context.dependencies.validationErrors(context.dom.form, error, {
    nombre: context.dom.nombreInput,
    descripcion: context.dom.descripcionInput,
  });
};

const renderLoading = (context, loading) => {
  context.state.submitting = loading;
  return renderBusyButton(context.dom.saveButton, loading);
};

// ======================================================
// ACCIONES DEL FORMULARIO
// ======================================================

const openCreate = (context) => {
  if (context.state.submitting) return false;
  renderResetForm(context);
  context.dom.modalTitle.textContent = "Nueva área de conocimiento";
  context.modal.show();
  return true;
};

const openEdit = (context, area) => {
  if (context.state.submitting) return false;
  renderResetForm(context);
  context.dom.idInput.value = String(area.id);
  context.dom.nombreInput.value = area.nombre;
  context.dom.descripcionInput.value = area.descripcion ?? "";
  context.dom.modalTitle.textContent = "Editar área de conocimiento";
  context.modal.show();
  return true;
};

const close = (context) => {
  context.modal.hide();
  return true;
};

// ======================================================
// EVENTOS
// ======================================================

const handleSubmit = async (context, event) => {
  event.preventDefault();
  if (context.state.submitting) return { success: false, reason: "busy" };

  try {
    const data = getFormData(context);
    const fieldErrors = areaConocimientoFormValidation.validate(data.request);
    renderValidation(context, "nombre", fieldErrors.nombre);
    renderValidation(context, "descripcion", fieldErrors.descripcion);
    if (Object.keys(fieldErrors).length) return { success: false, reason: "invalid" };

    renderLoading(context, true);
    const result = await context.onSubmit(data);
    return result;
  } catch (error) {
    const result = context.onError(errors.createClientError(error));
    return result;
  } finally {
    renderLoading(context, false);
  }
};

const handleFieldInput = (context, field) => {
  try {
    const fieldErrors = areaConocimientoFormValidation.validate(getFormData(context).request);
    renderValidation(context, field, fieldErrors[field]);
  } catch (error) {
    const result = context.onError(errors.createClientError(error));
    return result;
  }
};

const initFieldEvents = (context) => {
  context.dom.nombreInput.addEventListener("input", handleFieldInput.bind(null, context, "nombre"));
  context.dom.descripcionInput.addEventListener("input", handleFieldInput.bind(null, context, "descripcion"));
  return true;
};

const initSubmitEvent = (context) => {
  context.dom.form.addEventListener("submit", handleSubmit.bind(null, context));
  return true;
};

const initEvents = (context) => {
  const fieldsReady = initFieldEvents(context);
  const submitReady = initSubmitEvent(context);
  return fieldsReady && submitReady;
};

// ======================================================
// INICIALIZACIÓN DEL COMPONENTE
// ======================================================

const init = (dom, dependencies, onError, onSubmit) => {
  if (!validateDom(dom)) return null;
  if (!dependencies.modalFactory || typeof onError !== "function") {
    return null;
  }

  const context = createContext(dom, dependencies, onSubmit, onError);
  if (!initEvents(context)) return null;

  return context;
};

export default { init, openCreate, openEdit, close, renderServerErrors };
