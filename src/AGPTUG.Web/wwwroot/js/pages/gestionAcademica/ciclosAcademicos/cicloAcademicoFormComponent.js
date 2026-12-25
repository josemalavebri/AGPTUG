// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions } from "../../../components/ui/selectOptions.js";
import { renderBusyButton } from "../../../components/ui/busyButton.js";
import { validateField } from "../../../components/ui/formValidation.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.modal = context.dependencies.bootstrap.Modal.getOrCreateInstance(context.dom.modalElement);
  context.state.validationRules = {
    nombre: {
      input: context.dom.nombreInput,
      validate: (value) => {
        if (!value)
          return "El nombre del ciclo es obligatorio.";
        if (value.length > 100) {
          return "El nombre no puede superar los 100 caracteres.";
        }
        return null;
      }
    },
    fechaInicio: {
      input: context.dom.fechaInicioInput,
      validate: (value) => {
        if (!value)
          return "La fecha de inicio es obligatoria.";
        return null;
      }
    },
    fechaFin: {
      input: context.dom.fechaFinInput,
      validate: (value) => {
        if (!value)
          return "La fecha de finalización es obligatoria.";
        return null;
      }
    },
    estadoCicloId: {
      input: context.dom.estadoCicloSelect,
      validate: (value) => {
        if (!value)
          return "Debe seleccionar un estado.";
        const id = Number(value);
        if (!Number.isInteger(id) || id <= 0) {
          return "El estado seleccionado no es válido.";
        }
        return null;
      }
    }
  };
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
  let isValid = true;
  Object.values(context.state.validationRules).forEach((rule) => {
    if (!validateField(rule.input, rule.validate)) {
      isValid = false;
    }
  });
  return isValid;
};

const reset = (context) => {
  context.dom.form?.reset();
  if (context.dom.cicloIdInput)
    context.dom.cicloIdInput.value = "";
  context.dom.form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });
  context.dom.form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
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

const handleInput = async (context, rule) => {
  try {
    validateField(rule.input, rule.validate);
    if (rule.input === context.dom.fechaInicioInput) {
      validateField(context.state.validationRules.fechaFin.input, context.state.validationRules.fechaFin.validate);
    }
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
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
    return await onSubmit?.({ id, request });
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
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
