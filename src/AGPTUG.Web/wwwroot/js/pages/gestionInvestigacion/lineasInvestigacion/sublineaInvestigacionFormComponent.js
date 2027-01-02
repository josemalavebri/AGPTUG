// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, renderBusyButton, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import sublineaInvestigacionFormValidation from "./sublineaInvestigacionFormValidation.js";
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
  return Boolean(dom && dom.form && dom.modalElement && dom.modalTitle && dom.idInput && dom.lineaSelect && dom.nombreInput && dom.descripcionInput && dom.saveButton);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const validateName = (context) => {
  const message = sublineaInvestigacionFormValidation.validate(getFormData(context).request).nombre;
  renderFieldError(context.dom.nombreInput, message);
  context.dom.nombreInput.classList.toggle("is-valid", !message && Boolean(context.dom.nombreInput.value.trim()));
  return !message;
};

const validateDescription = (context) => {
  const message = sublineaInvestigacionFormValidation.validate(getFormData(context).request).descripcion;
  renderFieldError(context.dom.descripcionInput, message);
  context.dom.descripcionInput.classList.toggle("is-valid", !message && Boolean(context.dom.descripcionInput.value.trim()));
  return !message;
};

const validateLinea = (context) => {
  const message = sublineaInvestigacionFormValidation.validate(getFormData(context).request).lineaInvestigacionId;
  renderFieldError(context.dom.lineaSelect, message);
  context.dom.lineaSelect.classList.toggle("is-valid", !message && Boolean(context.dom.lineaSelect.value));
  return !message;
};

const reset = (context) => {
  context.dom.form.reset();
  context.dom.idInput.value = "";
  clearFormValidation(context.dom.form);
  return true;
};

const getFormData = (context) => {
  return ({
    id: Number(context.dom.idInput.value) || null,
    request: {
      nombre: context.dom.nombreInput.value.trim(),
      descripcion: context.dom.descripcionInput.value.trim(),
      lineaInvestigacionId: Number(context.dom.lineaSelect.value)
    }
  });
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    nombre: context.dom.nombreInput,
    descripcion: context.dom.descripcionInput,
    lineaInvestigacionId: context.dom.lineaSelect
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderLineas = (context, lineas, selectedId = "") => {
  const options = lineas.map(({ id, nombre }) => ({ value: Number(id), label: nombre }));
  return renderOptions(context.dom.lineaSelect, options, { placeholder: { label: "Seleccione una línea" }, selectedIds: [Number(selectedId)] });
};

const setLoading = (context, loading) => {
  return renderBusyButton(context.dom.saveButton, loading);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const openCreate = (context, lineas, lineaId = null) => {
  reset(context);
  renderLineas(context, lineas, lineaId ?? "");
  context.dom.modalTitle.textContent = "Nueva sublínea";
  context.state.modal.show();
  return true;
};

const openEdit = (context, sublinea, lineas) => {
  reset(context);
  context.dom.idInput.value = sublinea.id;
  context.dom.nombreInput.value = sublinea.nombre ?? "";
  context.dom.descripcionInput.value = sublinea.descripcion ?? "";
  renderLineas(context, lineas, sublinea.lineaInvestigacionId);
  context.dom.modalTitle.textContent = "Editar sublínea";
  context.state.modal.show();
  return true;
};

const close = (context) => {
  return context.state.modal.hide();
};

const handleNombreInput = async (context, ...args) => {
  try {
    const result = await validateName(context, ...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleDescripcionInput = async (context, ...args) => {
  try {
    const result = await validateDescription(context, ...args);
    return result;
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleLineaSelectInput = async (context, ...args) => {
  try {
    const result = await validateLinea(context, ...args);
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
    const validName = validateName(context);
    const validDescription = validateDescription(context);
    const isValid = validName && validDescription;
    const hasValidLinea = validateLinea(context);
    if (!isValid || !hasValidLinea)
      return false;
    const result = await onSubmit?.(getFormData(context));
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

const initEvents = (context, onSubmit) => {
  if (!context.dom.form)
    return false;
  initNombreInputEvent(context);
  initNombreInputChangeEvent(context);
  initDescripcionInputEvent(context);
  initDescripcionInputChangeEvent(context);
  initLineaSelectInputEvent(context);
  initLineaSelectChangeEvent(context);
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

const initLineaSelectInputEvent = (context) => {
  context.dom.lineaSelect.addEventListener("input", handleLineaSelectInput.bind(null, context));
  return true;
};

const initLineaSelectChangeEvent = (context) => {
  context.dom.lineaSelect.addEventListener("change", handleLineaSelectInput.bind(null, context));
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

export default { init, openCreate, openEdit, close, setLoading, showServerErrors, validateDom };
