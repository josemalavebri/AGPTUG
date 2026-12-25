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
  context.state.defaultButtonHtml = context.dom.saveButton?.innerHTML;
  context.state.requirePassword = false;
  context.state.validationRules = {
    nombres: {
      input: context.dom.nombresInput,
      validate: (value) => {
        if (!value)
          return "Los nombres son obligatorios.";
        return null;
      }
    },
    apellidos: {
      input: context.dom.apellidosInput,
      validate: (value) => {
        if (!value)
          return "Los apellidos son obligatorios.";
        return null;
      }
    },
    cedula: {
      input: context.dom.cedulaInput,
      validate: (value) => {
        if (!value)
          return "La cédula es obligatoria.";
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
    telefono: {
      input: context.dom.telefonoInput,
      validate: (value) => {
        if (!value)
          return "El teléfono es obligatorio.";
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
  return Boolean(dom && dom.rolesSelect && dom.cedulaInput && dom.nombresInput && dom.apellidosInput && dom.correoInput && dom.telefonoInput && dom.carreraSelect && dom.usuarioIdInput && dom.saveButton && dom.form);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSelectedRoleIds = (context) => {
  return Array.from(context.dom.rolesSelect.selectedOptions).map((option) => Number(option.value));
};

const validateField = (context, rule) => {
  if (!rule.input)
    return false;
  const value = rule.input.value.trim();
  const error = rule.validate(value);
  setFieldValidation(context, rule.input, error);
  return !error;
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
  setFieldValidation(context, context.dom.rolesSelect, error);
  return !error;
};

const validate = (context) => {
  let isValid = true;
  Object.entries(context.state.validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && !context.state.requirePassword)
      return;
    if (!validateField(context, rule)) {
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
    correo: context.dom.correoInput.value.trim(),
    telefono: context.dom.telefonoInput.value.trim(),
    carreraId: Number(context.dom.carreraSelect.value),
    rolesIds: getSelectedRoleIds(context)
  };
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
  clearValidation(context);
  return true;
};

const setFieldValidation = (context, input, error) => {
  if (!input)
    return;
  const feedback = input.nextElementSibling;
  input.classList.remove("is-valid", "is-invalid");
  if (error) {
    input.classList.add("is-invalid");
    if (feedback?.classList.contains("invalid-feedback")) {
      feedback.textContent = error;
    }
    return;
  }
  input.classList.add("is-valid");
  if (feedback?.classList.contains("invalid-feedback")) {
    feedback.textContent = "";
  }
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
  }
  if (context.dom.correoInput) {
    context.dom.correoInput.value = usuario.correo ?? "";
  }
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
  clearValidation(context);
};

const clearValidation = (context) => {
  context.dom.form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });
  context.dom.form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
  return true;
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    cedula: context.dom.cedulaInput,
    nombres: context.dom.nombresInput,
    apellidos: context.dom.apellidosInput,
    correo: context.dom.correoInput,
    telefono: context.dom.telefonoInput,
    carreraId: context.dom.carreraSelect,
    password: context.dom.contrasenaInput,
    rolesIds: context.dom.rolesSelect
  });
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
  if (!context.dom.rolesSelect)
    return;
  context.dom.rolesSelect.replaceChildren();
  roles.forEach((role) => {
    const option = context.dependencies.root.createElement("option");
    option.value = Number(role.id);
    option.textContent = role.nombre;
    option.selected = selectedIds.includes(Number(role.id));
    context.dom.rolesSelect.appendChild(option);
  });
};

const setLoading = (context, loading) => {
  if (!context.dom.saveButton)
    return;
  context.dom.saveButton.disabled = loading;
  context.dom.saveButton.innerHTML = loading ? "<span class=\"spinner-border spinner-border-sm me-2\"></span>Guardando..." : context.state.defaultButtonHtml;
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleInput = async (context, rule) => {
  try {
    validateField(context, rule);
    return true;
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

const handleRolesSelectChange = async (context, ...args) => {
  try {
    return await validateRoles(context, ...args);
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
    if (!validate(context))
      return false;
    return await onSubmit?.(getData(context));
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

const initLiveValidationEvents = (context) => {
  Object.entries(context.state.validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && !context.state.requirePassword)
      return;
    initInputEvent(context, rule);
    initInputChangeEvent(context, rule);
  });
  initRolesSelectChangeEvent(context);
  return true;
};

const initEvents = (context, onSubmit, options = {}) => {
  if (!context.dom.form)
    return false;
  configurePassword(context, options.requirePassword ?? false);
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

const initRolesSelectChangeEvent = (context) => {
  context.dom.rolesSelect?.addEventListener("change", handleRolesSelectChange.bind(null, context));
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

export default { init, initEvents, getData, setData, renderRoles, setLoading, reset, validate, clearValidation, showServerErrors, validateDom };
