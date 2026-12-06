// Archivo: usuarioFormComponent.js

const form = document.querySelector("#usuarioForm");
const modalElement = document.querySelector("#usuarioModal");

const modalTitle = document.querySelector("#usuarioModalLabel");
const usuarioIdInput = document.querySelector("#usuarioId");

const nombresInput = document.querySelector("#nombresInput");
const apellidosInput = document.querySelector("#apellidosInput");
const cedulaInput = document.querySelector("#cedulaInput");
const correoInput = document.querySelector("#correoInput");
const telefonoInput = document.querySelector("#telefonoInput");

const tipoTrabajoSelect = document.querySelector("#tipoTrabajoSelect");

const contrasenaInput = document.querySelector("#contrasenaInput");
const passwordGroup = document.querySelector("#passwordGroup");

const rolesSelect = document.querySelector("#rolesSelect");
const saveButton = document.querySelector("#saveUsuarioButton");

let modal = null;

// ======================================================
// MODAL
// ======================================================

const initializeModal = () => {
  if (!modalElement) return;

  if (!window.bootstrap?.Modal) {
    throw new Error("Bootstrap Modal no está disponible.");
  }

  modal = window.bootstrap.Modal.getOrCreateInstance(modalElement);
};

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
// ESTADOS VISUALES DE VALIDACIÓN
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

const validateForm = () => {
  let isValid = true;

  Object.entries(validationRules).forEach(([key, rule]) => {
    if (key === "contrasena" && contrasenaInput.disabled) return;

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
  Object.values(validationRules).forEach((rule) => {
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
// FORMULARIO
// ======================================================

const reset = () => {
  form?.reset();

  if (usuarioIdInput) usuarioIdInput.value = "";

  if (rolesSelect) rolesSelect.selectedIndex = -1;

  if (contrasenaInput) contrasenaInput.value = "";

  form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });

  form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
};

const configureCreateMode = () => {
  modalTitle.textContent = "Nuevo usuario";

  passwordGroup?.classList.remove("d-none");

  contrasenaInput.required = true;
  contrasenaInput.disabled = false;
};

const configureEditMode = () => {
  modalTitle.textContent = "Editar usuario";

  passwordGroup?.classList.add("d-none");

  contrasenaInput.required = false;
  contrasenaInput.disabled = true;
};

const openCreate = (roles = []) => {
  reset();

  configureCreateMode();
  renderRoles(roles);

  modal?.show();
};

const openEdit = (usuario, roles = []) => {
  reset();

  configureEditMode();

  usuarioIdInput.value = usuario.id;

  nombresInput.value = usuario.nombres ?? "";
  apellidosInput.value = usuario.apellidos ?? "";
  cedulaInput.value = usuario.cedula ?? "";
  correoInput.value = usuario.correoPersonal ?? "";
  telefonoInput.value = usuario.telefono ?? "";

  tipoTrabajoSelect.value = String(usuario.tipoTrabajoTitulacionId ?? "");

  const selectedIds = (usuario.roles ?? [])
    .filter((role) => role.activo)
    .map((role) => Number(role.rolId));

  renderRoles(roles, selectedIds);

  modal?.show();
};

const close = () => {
  modal?.hide();
};

// ======================================================
// DATOS DEL FORMULARIO
// ======================================================

const getFormData = () => {
  const id = usuarioIdInput.value ? Number(usuarioIdInput.value) : null;

  const request = {
    cedula: cedulaInput.value.trim(),
    nombres: nombresInput.value.trim(),
    apellidos: apellidosInput.value.trim(),
    correoPersonal: correoInput.value.trim(),
    telefono: telefonoInput.value.trim() || null,
    tipoTrabajoTitulacionId: Number(tipoTrabajoSelect.value),
    rolesIds: getSelectedRoleIds(),
  };

  if (id === null) {
    request.password = contrasenaInput.value;
  }

  return { id, request };
};

// ======================================================
// ESTADO DE CARGA
// ======================================================

const setLoading = (loading) => {
  if (!saveButton) return;

  saveButton.disabled = loading;
  saveButton.textContent = loading ? "Guardando..." : "Guardar";
};

// ======================================================
// INICIALIZACIÓN
// ======================================================

const init = (onSubmit) => {
  if (!form) return;

  initializeModal();
  initializeLiveValidation();

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (!validateForm()) return;

    const { id, request } = getFormData();

    await onSubmit?.({ id, request });
  });
};

export default {
  init,
  openCreate,
  openEdit,
  close,
  setLoading,
};
