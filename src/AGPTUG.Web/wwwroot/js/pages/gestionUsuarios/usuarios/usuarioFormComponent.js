// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, getSelectedNumericValues, renderBusyButtonHtml, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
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
  context.state.validationRules = {
    nombres: {
      input: context.dom.nombresInput,
      validate: (value) => {
        if (!value)
          return "Los nombres son obligatorios.";
        if (!/^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$/u.test(value))
          return "Los nombres contienen caracteres no válidos.";
        return null;
      }
    },
    apellidos: {
      input: context.dom.apellidosInput,
      validate: (value) => {
        if (!value)
          return "Los apellidos son obligatorios.";
        if (!/^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$/u.test(value))
          return "Los apellidos contienen caracteres no válidos.";
        return null;
      }
    },
    cedula: {
      input: context.dom.cedulaInput,
      validate: (value) => {
        if (!value)
          return "La cédula es obligatoria.";
        if (!/^[0-9]{10}$/.test(value))
          return "La cédula debe contener exactamente 10 dígitos.";
        return null;
      }
    },
    correo: {
      input: context.dom.correoInput,
      validate: (value) => {
        if (!value)
          return "El correo electrónico es obligatorio.";
        return null;
      }
    },
    correoInstitucional: {
      input: context.dom.correoInstitucionalInput,
      validate: (value) => value && !context.dom.correoInstitucionalInput.checkValidity()
        ? "El correo institucional no es válido." : null
    },
    telefono: {
      input: context.dom.telefonoInput,
      validate: (value) => {
        if (!value)
          return "El teléfono es obligatorio.";
        if (!/^[0-9]{10}$/.test(value))
          return "El teléfono debe contener exactamente 10 dígitos.";
        return null;
      }
    },
    carrera: {
      input: context.dom.carreraSelect,
      validate: (value) => (value ? null : "Debe seleccionar una carrera.")
    },
    contrasena: {
      input: context.dom.contrasenaInput,
      validate: (value) => {
        if (!value)
          return "La contraseña es obligatoria.";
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
  return Boolean(dom && dom.rolesSelect && dom.cedulaInput && dom.nombresInput && dom.apellidosInput && dom.correoInput && dom.correoInstitucionalInput && dom.telefonoInput && dom.carreraSelect && dom.usuarioIdInput && dom.saveButton && dom.form);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSelectedRoleIds = (context) => {
  return getSelectedNumericValues(context.dom.rolesSelect);
};

const validateRule = (rule) => {
  const message = rule.validate(rule.input.value.trim());
  rule.input.classList.remove("is-valid");
  renderFieldError(rule.input, message);
  return !message;
};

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

const validateRoles = (context) => {
  const ids = getSelectedRoleIds(context);
  let error = null;
  if (ids.length === 0) {
    error = "Debe asignar al menos un rol.";
  }
  else if (ids.some((id) => !Number.isInteger(id) || id <= 0)) {
    error = "Los identificadores de roles no son válidos.";
  }
  else if (new Set(ids).size !== ids.length) {
    error = "No se permiten roles duplicados.";
  }
  context.dom.rolesSelect.classList.remove("is-valid");
  renderFieldError(context.dom.rolesSelect, error);
  return !error;
};

const validate = (context) => {
  let isValid = true;
  Object.entries(context.state.validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && !context.state.requirePassword)
      return;
    if (!validateRule(rule)) {
      isValid = false;
    }
  });
  if (!validateRoles(context)) {
    isValid = false;
  }
  return isValid;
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

const showServerErrors = (context, error) => {
  const fields = {
    cedula: context.dom.cedulaInput,
    nombres: context.dom.nombresInput,
    apellidos: context.dom.apellidosInput,
    correoPersonal: context.dom.correoInput,
    correoInstitucional: context.dom.correoInstitucionalInput,
    telefono: context.dom.telefonoInput,
    carreraId: context.dom.carreraSelect,
    password: context.dom.contrasenaInput,
    rolesIds: context.dom.rolesSelect
  };
  const displayed = context.dependencies.showValidationErrors(context.dom.form, error, fields);
  if (!displayed)
    return false;
  context.dom.form.querySelectorAll(".is-valid").forEach((input) => input.classList.remove("is-valid"));
  const validationErrors = error.validationErrors;
  if (!validationErrors || typeof validationErrors !== "object" || Array.isArray(validationErrors))
    return true;
  const invalidFields = new Set(Object.keys(validationErrors).map((field) =>
    field.replace(/^\$\./, "").split(/[.\[]/)[0]));
  if (invalidFields.size === 0 || [...invalidFields].some((field) => !Object.hasOwn(fields, field)))
    return true;
  Object.entries(fields).forEach(([name, input]) => {
    if (!input || input.disabled || input.readOnly || invalidFields.has(name))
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

const handleInput = async (context, rule) => {
  try {
    rule.input.classList.remove("is-valid");
    renderFieldError(rule.input, null);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleRestrictedInput = async (context, input, disallowed) => {
  try {
    sanitizeInput(input, disallowed);
    input.classList.remove("is-valid");
    renderFieldError(input, null);
    return true;
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleRolesSelectChange = async (context, ...args) => {
  try {
    return await validateRoles(context, ...args);
  }
  catch (error) {
    return context.onError(errors.normalizeClientError(error));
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
    return await onSubmit?.(getData(context));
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
  initRestrictedInputEvent(context, context.dom.nombresInput, /[^\p{L}\p{M} '-]/gu);
  initRestrictedInputEvent(context, context.dom.apellidosInput, /[^\p{L}\p{M} '-]/gu);
  initRestrictedInputEvent(context, context.dom.cedulaInput, /[^0-9]/g);
  initRestrictedInputEvent(context, context.dom.telefonoInput, /[^0-9]/g);
  Object.entries(context.state.validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && !context.state.requirePassword)
      return;
    if (!["nombres", "apellidos", "cedula", "telefono"].includes(key))
      initInputEvent(context, rule);
    initInputChangeEvent(context, rule);
  });
  initRolesSelectChangeEvent(context);
  return true;
};

const initRestrictedInputEvent = (context, input, disallowed) => {
  input?.addEventListener("input", handleRestrictedInput.bind(null, context, input, disallowed));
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

const initInputEvent = (context, rule) => {
  rule.input?.addEventListener("input", handleInput.bind(null, context, rule));
  return true;
};

const initInputChangeEvent = (context, rule) => {
  rule.input?.addEventListener("change", handleInput.bind(null, context, rule));
  return true;
};

const initRolesSelectChangeEvent = (context) => {
  context.dom.rolesSelect?.addEventListener("change", handleRolesSelectChange.bind(null, context));
  return true;
};

const initFormSubmitEvent = (context, onSubmit, validateWithServer) => {
  context.dom.form.addEventListener("submit", handleFormSubmit.bind(null, context, onSubmit, validateWithServer));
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

export default { init, initEvents, getData, setData, renderRoles, setLoading, reset, validate, showServerErrors, validateDom };
