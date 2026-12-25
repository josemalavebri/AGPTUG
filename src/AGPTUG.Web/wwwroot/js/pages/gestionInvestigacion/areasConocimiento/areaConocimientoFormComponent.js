// ======================================================
// IMPORTACIONES
// ======================================================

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

const getNameError = (context) => {
  const name = context.dom.nombreInput.value.trim();
  if (!name) return "El nombre del área es obligatorio.";
  if (name.length > 150)
    return "El nombre no puede superar los 150 caracteres.";
  return "";
};

const getFormData = (context) => {
  return {
    id: Number(context.dom.idInput.value) || null,
    request: { nombre: context.dom.nombreInput.value.trim() },
  };
};

// ======================================================
// RENDERIZADO Y VALIDACIÓN VISUAL
// ======================================================

const renderNameError = (context, message) => {
  context.dom.nombreInput.classList.toggle("is-invalid", Boolean(message));
  context.dom.nombreFeedback.textContent = message;
};

const renderResetForm = (context) => {
  context.dom.form.reset();
  context.dom.idInput.value = "";
  renderNameError(context, "");
  context.dom.form.querySelector("[data-validation-summary]")?.remove();
};

const validateName = (context) => {
  const message = getNameError(context);
  renderNameError(context, message);
  return message.length === 0;
};

const renderServerErrors = (context, error) => {
  return context.dependencies.validationErrors(context.dom.form, error, {
    nombre: context.dom.nombreInput,
  });
};

const renderLoading = (context, loading) => {
  context.state.submitting = loading;
  context.dom.saveButton.disabled = loading;
  context.dom.saveButton.textContent = loading ? "Guardando..." : "Guardar";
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
    if (!validateName(context)) return { success: false, reason: "invalid" };

    renderLoading(context, true);
    return await context.onSubmit(getFormData(context));
  } catch (error) {
    return context.onError(errors.createClientError(error));
  } finally {
    renderLoading(context, false);
  }
};

const handleNameInput = (context) => {
  try {
    return validateName(context);
  } catch (error) {
    return context.onError(errors.createClientError(error));
  }
};

const initNameEvent = (context) => {
  context.dom.nombreInput.addEventListener(
    "input",
    handleNameInput.bind(null, context),
  );
  return true;
};

const initSubmitEvent = (context) => {
  context.dom.form.addEventListener("submit", handleSubmit.bind(null, context));
  return true;
};

const initEvents = (context) => {
  const nameReady = initNameEvent(context);
  const submitReady = initSubmitEvent(context);
  return nameReady && submitReady;
};

// ======================================================
// INICIALIZACIÓN DEL COMPONENTE
// ======================================================

const init = (dom, dependencies, onSubmit, onError) => {
  if (!validateDom(dom)) return null;
  if (!dependencies.modalFactory || typeof onError !== "function")
    return null;

  const context = createContext(dom, dependencies, onSubmit, onError);
  if (!initEvents(context)) return null;

  return context;
};

export default { init, openCreate, openEdit, close, renderServerErrors };
