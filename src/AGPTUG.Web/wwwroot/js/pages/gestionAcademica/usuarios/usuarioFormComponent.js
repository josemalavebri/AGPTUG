const form = document.querySelector("#usuarioForm");

const usuarioIdInput = document.querySelector("#usuarioId");

const nombresInput = document.querySelector("#nombresInput");
const apellidosInput = document.querySelector("#apellidosInput");
const cedulaInput = document.querySelector("#cedulaInput");
const correoInput = document.querySelector("#correoInput");
const telefonoInput = document.querySelector("#telefonoInput");

const tipoTrabajoSelect = document.querySelector("#tipoTrabajoSelect");
const carreraSelect = document.querySelector("#carreraSelect");

const contrasenaInput = document.querySelector("#contrasenaInput");
const passwordGroup = document.querySelector("#passwordGroup");

const rolesSelect = document.querySelector("#rolesSelect");
const saveButton = document.querySelector("#saveUsuarioButton");

const defaultButtonHtml = saveButton?.innerHTML;

let requirePassword = false;

// ======================================================
// ROLES
// ======================================================

const renderRoles = (roles = [], selectedIds = []) => {
  if (!rolesSelect) return;

  rolesSelect.replaceChildren();

  roles.forEach((role) => {
    const option = document.createElement("option");

    option.value = Number(role.id);
    option.textContent = role.nombre;
    option.selected = selectedIds.includes(Number(role.id));

    rolesSelect.appendChild(option);
  });
};

const getSelectedRoleIds = () =>
  Array.from(rolesSelect.selectedOptions).map((option) => Number(option.value));

// ======================================================
// VALIDACIONES
// ======================================================

const validationRules = {
  nombres: {
    input: nombresInput,
    validate: (value) => {
      if (!value) return "Los nombres son obligatorios.";

      if (value.length > 100) {
        return "Los nombres no pueden superar los 100 caracteres.";
      }

      if (!/^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$/u.test(value)) {
        return "Los nombres contienen caracteres no válidos.";
      }

      return null;
    },
  },

  apellidos: {
    input: apellidosInput,
    validate: (value) => {
      if (!value) return "Los apellidos son obligatorios.";

      if (value.length > 100) {
        return "Los apellidos no pueden superar los 100 caracteres.";
      }

      if (!/^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$/u.test(value)) {
        return "Los apellidos contienen caracteres no válidos.";
      }

      return null;
    },
  },

  cedula: {
    input: cedulaInput,
    validate: (value) => {
      if (!value) return "La cédula es obligatoria.";

      if (!/^[0-9]{10}$/.test(value)) {
        return "La cédula debe contener exactamente 10 dígitos.";
      }

      return null;
    },
  },

  correo: {
    input: correoInput,
    validate: (value) => {
      if (!value) return "El correo electrónico es obligatorio.";

      if (value.length > 150) {
        return "El correo no puede superar los 150 caracteres.";
      }

      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
        return "El correo electrónico no tiene un formato válido.";
      }

      return null;
    },
  },

  telefono: {
    input: telefonoInput,
    validate: (value) => {
      if (!value) return null;

      if (!/^[0-9]{10,20}$/.test(value)) {
        return "El teléfono debe contener entre 10 y 20 dígitos.";
      }

      return null;
    },
  },

  tipoTrabajo: {
    input: tipoTrabajoSelect,
    validate: (value) => {
      if (!["1", "2"].includes(value)) {
        return "Seleccione un tipo de trabajo válido.";
      }

      return null;
    },
  },

  contrasena: {
    input: contrasenaInput,
    validate: (value) => {
      if (!value) return "La contraseña es obligatoria.";

      if (value.length < 8) {
        return "La contraseña debe contener al menos 8 caracteres.";
      }

      return null;
    },
  },
};

// ======================================================
// ESTADOS VISUALES
// ======================================================

const setFieldValidation = (input, error) => {
  if (!input) return;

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

const validateField = (rule) => {
  if (!rule.input) return false;

  const value = rule.input.value.trim();
  const error = rule.validate(value);

  setFieldValidation(rule.input, error);

  return !error;
};

const validateRoles = () => {
  const ids = getSelectedRoleIds();

  let error = null;

  if (ids.length === 0) {
    error = "Debe asignar al menos un rol.";
  } else if (ids.some((id) => !Number.isInteger(id) || id <= 0)) {
    error = "Los identificadores de roles no son válidos.";
  } else if (new Set(ids).size !== ids.length) {
    error = "No se permiten roles duplicados.";
  }

  setFieldValidation(rolesSelect, error);

  return !error;
};

const validate = () => {
  let isValid = true;

  Object.entries(validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && !requirePassword) return;

    if (!validateField(rule)) {
      isValid = false;
    }
  });

  if (!validateRoles()) {
    isValid = false;
  }

  return isValid;
};

// ======================================================
// VALIDACIÓN EN TIEMPO REAL
// ======================================================

const initializeLiveValidation = () => {
  Object.entries(validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && !requirePassword) return;

    rule.input?.addEventListener("input", () => {
      validateField(rule);
    });

    rule.input?.addEventListener("change", () => {
      validateField(rule);
    });
  });

  rolesSelect?.addEventListener("change", validateRoles);
};

// ======================================================
// CONFIGURACIÓN
// ======================================================

const configurePassword = (required) => {
  requirePassword = required;

  if (passwordGroup) {
    passwordGroup.classList.toggle("d-none", !required);
  }

  if (contrasenaInput) {
    contrasenaInput.required = required;
    contrasenaInput.disabled = !required;
  }
};

// ======================================================
// OBTENER DATOS
// ======================================================

const getData = () => {
  const request = {
    cedula: cedulaInput.value.trim(),
    nombres: nombresInput.value.trim(),
    apellidos: apellidosInput.value.trim(),
    correo: correoInput.value.trim(),
    telefono: telefonoInput.value.trim() || null,
    tipoTrabajoTitulacionId: Number(tipoTrabajoSelect.value),
    carreraId: carreraSelect?.value ? Number(carreraSelect.value) : null,
    rolesIds: getSelectedRoleIds(),
  };

  if (requirePassword) {
    request.password = contrasenaInput.value;
  }

  return request;
};

// ======================================================
// ESTABLECER DATOS
// ======================================================

const setData = (usuario) => {
  if (!usuario) return;

  if (usuarioIdInput) {
    usuarioIdInput.value = usuario.id ?? "";
  }

  if (nombresInput) {
    nombresInput.value = usuario.nombres ?? "";
  }

  if (apellidosInput) {
    apellidosInput.value = usuario.apellidos ?? "";
  }

  if (cedulaInput) {
    cedulaInput.value = usuario.cedula ?? "";
  }

  if (correoInput) {
    correoInput.value = usuario.correo ?? "";
  }

  if (telefonoInput) {
    telefonoInput.value = usuario.telefono ?? "";
  }

  if (tipoTrabajoSelect) {
    tipoTrabajoSelect.value = usuario.tipoTrabajoTitulacionId?.toString() ?? "";
  }

  if (carreraSelect) {
    carreraSelect.value = usuario.carreraId?.toString() ?? "";
  }

  if (contrasenaInput) {
    contrasenaInput.value = "";
  }

  const selectedIds =
    usuario.rolesIds ??
    usuario.roles
      ?.filter((role) => typeof role === "object")
      .map((role) => Number(role.id)) ??
    [];

  if (rolesSelect) {
    const roles = Array.from(rolesSelect.options).map((option) => ({
      id: Number(option.value),
      nombre: option.textContent,
    }));

    renderRoles(roles, selectedIds.map(Number));
  }

  clearValidation();
};

// ======================================================
// LIMPIAR FORMULARIO
// ======================================================

const clearValidation = () => {
  form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });

  form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
};

const reset = () => {
  form?.reset();

  if (usuarioIdInput) {
    usuarioIdInput.value = "";
  }

  if (rolesSelect) {
    Array.from(rolesSelect.options).forEach((option) => {
      option.selected = false;
    });
  }

  if (contrasenaInput) {
    contrasenaInput.value = "";
  }

  clearValidation();
};

// ======================================================
// ESTADO DE CARGA
// ======================================================

const setLoading = (loading) => {
  if (!saveButton) return;

  saveButton.disabled = loading;

  saveButton.innerHTML = loading
    ? '<span class="spinner-border spinner-border-sm me-2"></span>Guardando...'
    : defaultButtonHtml;
};

// ======================================================
// INICIALIZACIÓN
// ======================================================

const init = (onSubmit, options = {}) => {
  if (!form) return;

  configurePassword(options.requirePassword ?? false);

  initializeLiveValidation();

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (!validate()) return;

    await onSubmit?.(getData());
  });
};

export default {
  init,
  getData,
  setData,
  renderRoles,
  setLoading,
  reset,
  validate,
  clearValidation,
};
