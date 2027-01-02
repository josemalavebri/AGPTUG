// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, renderBusyButton, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import cicloAcademicoFormValidation from "./cicloAcademicoFormValidation.js";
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
  return Boolean(dom && dom.cicloIdInput && dom.modalTitle && dom.form && dom.modalElement && dom.nombreInput && dom.fechaInicioInput && dom.fechaFinInput && dom.estadoCicloSelect && dom.saveButton);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const validateForm = (context) => {
  const validation = cicloAcademicoFormValidation.validate(getFormData(context).request);
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    renderFieldState(input, validation[field]);
  });
  return Object.keys(validation).length === 0;
};

const getValidationFields = (context) => ({
  nombre: context.dom.nombreInput,
  fechaInicio: context.dom.fechaInicioInput,
  fechaFin: context.dom.fechaFinInput,
  estadoCicloId: context.dom.estadoCicloSelect
});

const renderFieldState = (input, message) => {
  renderFieldError(input, message ?? null);
  input.classList.toggle("is-valid", !message && Boolean(input.value.trim()));
};

const reset = (context) => {
  context.dom.form?.reset();
  if (context.dom.cicloIdInput)
    context.dom.cicloIdInput.value = "";
  clearFormValidation(context.dom.form);
  return true;
};

const getFormData = (context) => {
  const id = context.dom.cicloIdInput?.value ? Number(context.dom.cicloIdInput.value) : null;
  const request = {
    nombre: context.dom.nombreInput.value.trim(),
    fechaInicio: context.dom.fechaInicioInput.value,
    fechaFin: context.dom.fechaFinInput.value,
    estadoCicloId: Number(context.dom.estadoCicloSelect.value)
  };
  return { id, request };
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    nombre: context.dom.nombreInput,
    fechaInicio: context.dom.fechaInicioInput,
    fechaFin: context.dom.fechaFinInput,
    estadoCicloId: context.dom.estadoCicloSelect
  });
};

const configureCreateMode = (context) => {
  if (context.dom.modalTitle) {
    context.dom.modalTitle.textContent = "Nuevo ciclo académico";
  }
  return true;
};

const configureEditMode = (context) => {
  if (context.dom.modalTitle) {
    context.dom.modalTitle.textContent = "Editar ciclo académico";
  }
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderEstados = (context, estados = [], selectedId = null) => {
  const options = estados.map(({ id, nombre }) => ({ value: Number(id), label: nombre }));
  return renderOptions(context.dom.estadoCicloSelect, options, { placeholder: { label: "Seleccione un estado", disabled: true, selected: selectedId === null }, selectedIds: [Number(selectedId)] });
};

const setLoading = (context, loading) => {
  return renderBusyButton(context.dom.saveButton, loading);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const openCreate = (context, estados = []) => {
  reset(context);
  configureCreateMode(context);
  renderEstados(context, estados);
  context.state.modal?.show();
  return true;
};

const openEdit = (context, ciclo, estados = []) => {
  reset(context);
  configureEditMode(context);
  if (context.dom.cicloIdInput)
    context.dom.cicloIdInput.value = ciclo.id;
  context.dom.nombreInput.value = ciclo.nombre ?? "";
  context.dom.fechaInicioInput.value = ciclo.fechaInicio ?? "";
  context.dom.fechaFinInput.value = ciclo.fechaFin ?? "";
  renderEstados(context, estados, ciclo.estado?.id);
  context.state.modal?.show();
  return true;
};

const close = (context) => {
  context.state.modal?.hide();
  return true;
};

const handleInput = async (context, field, input) => {
  try {
    const validation = cicloAcademicoFormValidation.validate(getFormData(context).request);
    renderFieldState(input, validation[field]);
    if (field === "fechaInicio" && context.dom.fechaFinInput.value) {
      renderFieldState(context.dom.fechaFinInput, validation.fechaFin);
    }
    return true;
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
    if (!validateForm(context))
      return false;
    const { id, request } = getFormData(context);
    const result = await onSubmit?.({ id, request });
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
    initInputEvent(context, field, input);
    initInputChangeEvent(context, field, input);
  });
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
  input?.addEventListener("input", handleInput.bind(null, context, field, input));
  return true;
};

const initInputChangeEvent = (context, field, input) => {
  input?.addEventListener("change", handleInput.bind(null, context, field, input));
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
