// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, getSelectedNumericValues, renderBusyButtonHtml, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import usuarioFormValidation from "./usuarioFormValidation.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.defaultButtonHtml = context.dom.saveButton?.innerHTML;
  context.state.requirePassword = false;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.rolesSelect && dom.cedulaInput && dom.nombresInput && dom.apellidosInput && dom.correoInput && dom.correoInstitucionalInput && dom.telefonoInput && dom.carreraSelect && dom.usuarioIdInput && dom.saveButton && dom.form);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSelectedRoleIds = (context) => {
  return getSelectedNumericValues(context.dom.rolesSelect);
};

const getValidationFields = (context) => ({
  cedula: context.dom.cedulaInput,
  nombres: context.dom.nombresInput,
  apellidos: context.dom.apellidosInput,
  correoPersonal: context.dom.correoInput,
  correoInstitucional: context.dom.correoInstitucionalInput,
  telefono: context.dom.telefonoInput,
  carreraId: context.dom.carreraSelect,
  password: context.dom.contrasenaInput,
  rolesIds: context.dom.rolesSelect
});

const sanitizeInput = (input, disallowed) => {
  const original = input.value;
  const sanitized = original.replace(disallowed, "");
  if (sanitized === original)
    return;
  const caret = input.selectionStart;
  input.value = sanitized;
  if (typeof caret === "number" && typeof input.setSelectionRange === "function") {
    const newCaret = original.slice(0, caret).replace(disallowed, "").length;
    input.setSelectionRange(newCaret, newCaret);
  }
};

const validate = (context) => {
  const validation = usuarioFormValidation.validate(getData(context), {
    requirePassword: context.state.requirePassword
  });
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    if (!input || input.disabled || input.readOnly)
      return;
    renderValidatedField(context, field, input, validation[field]);
  });
  return Object.keys(validation).length === 0;
};

const renderValidatedField = (context, field, input, message) => {
  renderFieldError(input, message ?? null);
  const hasValue = field === "rolesIds"
    ? getSelectedRoleIds(context).length > 0
    : Boolean(input.value.trim());
  input.classList.toggle("is-valid", !message && hasValue);
  return !message;
};

const getData = (context) => {
  const request = {
    cedula: context.dom.cedulaInput.value.trim(),
    nombres: context.dom.nombresInput.value.trim(),
    apellidos: context.dom.apellidosInput.value.trim(),
    correoPersonal: context.dom.correoInput.value.trim(),
    correoInstitucional: context.dom.correoInstitucionalInput.value.trim() || null,
    telefono: context.dom.telefonoInput.value.trim(),
    carreraId: Number(context.dom.carreraSelect.value),
    rolesIds: getSelectedRoleIds(context)
  };
  if (!context.state.requirePassword) {
    delete request.cedula;
  }
  if (context.state.requirePassword) {
    request.password = context.dom.contrasenaInput.value;
  }
  return request;
};

const reset = (context) => {
  context.dom.form?.reset();
  if (context.dom.usuarioIdInput) {
    context.dom.usuarioIdInput.value = "";
  }
  if (context.dom.rolesSelect) {
    Array.from(context.dom.rolesSelect.options).forEach((option) => {
      option.selected = false;
    });
  }
  if (context.dom.contrasenaInput) {
    context.dom.contrasenaInput.value = "";
  }
  clearFormValidation(context.dom.form);
  return true;
};

const setData = (context, usuario) => {
  if (!usuario)
    return;
  if (context.dom.usuarioIdInput) {
    context.dom.usuarioIdInput.value = usuario.id ?? "";
  }
  if (context.dom.nombresInput) {
    context.dom.nombresInput.value = usuario.nombres ?? "";
  }
  if (context.dom.apellidosInput) {
    context.dom.apellidosInput.value = usuario.apellidos ?? "";
  }
  if (context.dom.cedulaInput) {
    context.dom.cedulaInput.value = usuario.cedula ?? "";
    context.dom.cedulaInput.readOnly = true;
  }
  if (context.dom.correoInput) {
    context.dom.correoInput.value = usuario.correoPersonal ?? usuario.correo ?? "";
  }
  context.dom.correoInstitucionalInput.value = usuario.correoInstitucional ?? "";
  if (context.dom.telefonoInput) {
    context.dom.telefonoInput.value = usuario.telefono ?? "";
  }
  if (context.dom.carreraSelect) {
    context.dom.carreraSelect.value = usuario.carreraId?.toString() ?? "";
  }
  if (context.dom.contrasenaInput) {
    context.dom.contrasenaInput.value = "";
  }
  const selectedIds = usuario.rolesIds ??
    usuario.roles
      ?.filter((role) => typeof role === "object")
      .map((role) => Number(role.id)) ??
    [];
  if (context.dom.rolesSelect) {
    const roles = Array.from(context.dom.rolesSelect.options).map((option) => ({
      id: Number(option.value),
      nombre: option.textContent
    }));
    renderRoles(context, roles, selectedIds.map(Number));
  }
  clearFormValidation(context.dom.form);
};

const showServerErrors = (context, error, additionalFields = {}) => {
  const fields = { ...getValidationFields(context), ...additionalFields };
  const displayed = context.dependencies.showValidationErrors(context.dom.form, error, fields);
  if (!displayed)
    return false;
  context.dom.form.querySelectorAll(".is-valid").forEach((input) => input.classList.remove("is-valid"));
  const validationErrors = error.validationErrors;
  if (!validationErrors || typeof validationErrors !== "object" || Array.isArray(validationErrors))
    return true;
  const invalidFields = new Set(Object.keys(validationErrors).map((field) =>
    field.replace(/^\$\./, "")));
  if (invalidFields.size === 0 || [...invalidFields].some((field) =>
    !Object.hasOwn(fields, field) && !Object.hasOwn(fields, field.split(/[.\[]/)[0])))
    return true;
  Object.entries(fields).forEach(([name, input]) => {
    if (!input || input.disabled || input.readOnly ||
        [...invalidFields].some((field) => field === name || field.startsWith(`${name}.`) || field.startsWith(`${name}[`)))
      return;
    const hasValue = input.multiple
      ? input.selectedOptions.length > 0
      : Boolean(input.value?.trim());
    if (hasValue)
      input.classList.add("is-valid");
  });
  return true;
};

const configurePassword = (context, required) => {
  context.state.requirePassword = required;
  if (context.dom.passwordGroup) {
    context.dom.passwordGroup.classList.toggle("d-none", !required);
  }
  if (context.dom.contrasenaInput) {
    context.dom.contrasenaInput.required = required;
    context.dom.contrasenaInput.disabled = !required;
  }
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderRoles = (context, roles = [], selectedIds = []) => {
  const options = roles.map(({ id, nombre }) => ({ value: Number(id), label: nombre }));
  return renderOptions(context.dom.rolesSelect, options, { selectedIds });
};

const setLoading = (context, loading) => {
  return renderBusyButtonHtml(context.dom.saveButton, loading, context.state.defaultButtonHtml);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const validateChangedField = (context, field, input) => {
  const validation = usuarioFormValidation.validate(getData(context), {
    requirePassword: context.state.requirePassword
  });
  return renderValidatedField(context, field, input, validation[field]);
};

const handleInput = async (context, field, input) => {
  try {
    return validateChangedField(context, field, input);
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleRestrictedInput = async (context, field, input, disallowed) => {
  try {
    sanitizeInput(input, disallowed);
    return validateChangedField(context, field, input);
  }
  catch (error) {
    const result = context.onError(errors.normalizeClientError(error));
    return result;
  }
};

const handleFormSubmit = async (context, onSubmit, validateWithServer, event) => {
  if (context.state.pendingSubmissions.has("handleFormSubmit")) {
    event.preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormSubmit");
  try {
    event.preventDefault();
    if (!validate(context) && !validateWithServer)
      return false;
    const result = await onSubmit?.(getData(context));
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
  initRestrictedInputEvent(context, "nombres", context.dom.nombresInput, /[^\p{L}\p{M} '-]/gu);
  initRestrictedInputEvent(context, "apellidos", context.dom.apellidosInput, /[^\p{L}\p{M} '-]/gu);
  initRestrictedInputEvent(context, "cedula", context.dom.cedulaInput, /[^0-9]/g);
  initRestrictedInputEvent(context, "telefono", context.dom.telefonoInput, /[^0-9]/g);
  Object.entries(getValidationFields(context)).forEach(([field, input]) => {
    if (!input || input.disabled || input.readOnly)
      return;
    if (!["nombres", "apellidos", "cedula", "telefono"].includes(field))
      initInputEvent(context, field, input);
    initInputChangeEvent(context, field, input);
  });
  return true;
};

const initRestrictedInputEvent = (context, field, input, disallowed) => {
  input?.addEventListener("input", handleRestrictedInput.bind(null, context, field, input, disallowed));
  return true;
};

const initEvents = (context, onSubmit, options = {}) => {
  if (!context.dom.form)
    return false;
  configurePassword(context, options.requirePassword ?? false);
  initLiveValidationEvents(context);
  initFormSubmitEvent(context, onSubmit, options.validateWithServer ?? false);
  return true;
};

const initInputEvent = (context, field, input) => {
  input.addEventListener("input", handleInput.bind(null, context, field, input));
  return true;
};

const initInputChangeEvent = (context, field, input) => {
  input.addEventListener("change", handleInput.bind(null, context, field, input));
  return true;
};

const initFormSubmitEvent = (context, onSubmit, validateWithServer) => {
  context.dom.form.addEventListener("submit", handleFormSubmit.bind(null, context, onSubmit, validateWithServer));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError, onSubmit, options) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  initEvents(context, onSubmit, options);
  return context;
};

export default { init, getData, setData, renderRoles, setLoading, reset, validate, showServerErrors, validateDom };
