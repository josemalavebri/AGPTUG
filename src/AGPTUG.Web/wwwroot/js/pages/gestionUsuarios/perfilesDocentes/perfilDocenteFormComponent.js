import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";
import showValidationErrors from "../../../components/ui/validationErrors.js";

const form = document.querySelector("#perfilDocenteForm");

const perfilDocenteIdInput = document.querySelector("#perfilDocenteId");
const personaSelect = document.querySelector("#personaSelect");
const tituloTercerNivelInput = document.querySelector(
  "#tituloTercerNivelInput",
);
const tituloCuartoNivelInput = document.querySelector(
  "#tituloCuartoNivelInput",
);
const tipoTrabajoSelect = document.querySelector("#tipoTrabajoSelect");
const areasConocimientoSelect = document.querySelector(
  "#areasConocimientoSelect",
);
const saveButton = document.querySelector("#savePerfilDocenteButton");

const defaultButtonHtml = saveButton?.innerHTML;

let personasDisponibles = [];

// ======================================================
// VALIDACIONES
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

const validateField = (input, validate) => {
  if (!input) return false;

  const error = validate(input.value.trim());

  setFieldValidation(input, error);

  return !error;
};

const validationRules = {
  persona: {
    input: personaSelect,
    validate: (value) =>
      Number.isInteger(Number(value)) && Number(value) > 0
        ? null
        : "Debe seleccionar una persona.",
  },

  tituloTercerNivel: {
    input: tituloTercerNivelInput,
    validate: (value) => {
      if (!value) return "El título de tercer nivel es obligatorio.";

      if (value.length > 200) {
        return "El título de tercer nivel no puede superar los 200 caracteres.";
      }

      return null;
    },
  },

  tipoTrabajo: {
    input: tipoTrabajoSelect,
    validate: (value) =>
      Number.isInteger(Number(value)) && Number(value) > 0
        ? null
        : "Debe seleccionar un tipo de trabajo de titulación.",
  },
};

// ======================================================
// ÁREAS DE CONOCIMIENTO
// ======================================================

const getSelectedAreaIds = () =>
  Array.from(areasConocimientoSelect?.selectedOptions ?? []).map((option) =>
    Number(option.value),
  );

const validateAreas = () => {
  const ids = getSelectedAreaIds();

  let error = null;

  if (ids.length === 0) {
    error = "Debe seleccionar al menos un área de conocimiento.";
  } else if (ids.some((id) => !Number.isInteger(id) || id <= 0)) {
    error = "Los identificadores de las áreas no son válidos.";
  } else if (new Set(ids).size !== ids.length) {
    error = "No se permiten áreas duplicadas.";
  }

  setFieldValidation(areasConocimientoSelect, error);

  return !error;
};

const validate = () => {
  let isValid = true;

  Object.values(validationRules).forEach((rule) => {
    if (!validateField(rule.input, rule.validate)) {
      isValid = false;
    }
  });

  if (!validateAreas()) {
    isValid = false;
  }

  return isValid;
};

// ======================================================
// CATÁLOGOS
// ======================================================

const renderPersonas = (personas = []) => {
  if (!personaSelect) return;

  personasDisponibles = personas;

  personaSelect.replaceChildren();

  const placeholder = document.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Seleccione una persona";
  placeholder.disabled = true;
  placeholder.selected = true;

  personaSelect.appendChild(placeholder);

  personas.forEach((persona) => {
    const option = document.createElement("option");

    option.value = Number(persona.id);
    option.textContent = `${persona.nombres} ${persona.apellidos} - ${persona.cedula}`;

    personaSelect.appendChild(option);
  });
};

const renderTiposTrabajo = (tipos = []) => {
  if (!tipoTrabajoSelect) return;

  tipoTrabajoSelect.replaceChildren();

  const placeholder = document.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Seleccione un tipo de trabajo";
  placeholder.disabled = true;
  placeholder.selected = true;

  tipoTrabajoSelect.appendChild(placeholder);

  tipos.forEach((tipo) => {
    const option = document.createElement("option");

    option.value = Number(tipo.id);
    option.textContent = tipo.nombre;

    tipoTrabajoSelect.appendChild(option);
  });
};

const renderAreasConocimiento = (areas = [], selectedIds = []) => {
  if (!areasConocimientoSelect) return;

  areasConocimientoSelect.replaceChildren();

  areas.forEach((area) => {
    const option = document.createElement("option");

    option.value = Number(area.id);
    option.textContent = area.nombre;
    option.selected = selectedIds.includes(Number(area.id));

    areasConocimientoSelect.appendChild(option);
  });
};

const loadCatalogs = async ({ personas = false } = {}) => {
  const [tipos, areas] = await Promise.all([
    perfilDocenteService.getTiposTrabajoTitulacion(),
    perfilDocenteService.getAreasConocimiento(),
  ]);

  renderTiposTrabajo(tipos);
  renderAreasConocimiento(areas);

  if (personas) {
    const disponibles = await perfilDocenteService.getPersonasDisponibles();

    renderPersonas(disponibles);
  }
};

// ======================================================
// OBTENER DATOS
// ======================================================

const getData = () => ({
  personaId: Number(personaSelect.value),
  tituloTercerNivel: tituloTercerNivelInput.value.trim(),
  tituloCuartoNivel: tituloCuartoNivelInput.value.trim() || null,
  tipoTrabajoTitulacionId: Number(tipoTrabajoSelect.value),
  areasConocimientoIds: getSelectedAreaIds(),
});

// ======================================================
// ESTABLECER DATOS
// ======================================================

const setData = (perfil) => {
  if (!perfil) return;

  if (perfilDocenteIdInput) {
    perfilDocenteIdInput.value = perfil.id ?? "";
  }

  if (tituloTercerNivelInput) {
    tituloTercerNivelInput.value = perfil.tituloTercerNivel ?? "";
  }

  if (tituloCuartoNivelInput) {
    tituloCuartoNivelInput.value = perfil.tituloCuartoNivel ?? "";
  }

  if (tipoTrabajoSelect) {
    tipoTrabajoSelect.value = perfil.tipoTrabajoTitulacionId?.toString() ?? "";
  }

  renderAreasConocimiento(
    Array.from(areasConocimientoSelect.options).map((option) => ({
      id: Number(option.value),
      nombre: option.textContent,
    })),
    perfil.areasConocimientoIds ?? [],
  );

  // En edición la persona no se puede cambiar.
  if (personaSelect) {
    personaSelect.replaceChildren();

    const option = document.createElement("option");
    option.value = Number(perfil.personaId);
    option.textContent = `${perfil.nombres} ${perfil.apellidos} - ${perfil.cedula}`;
    option.selected = true;

    personaSelect.appendChild(option);
    personaSelect.value = perfil.personaId.toString();
  }

  clearValidation();
};

// ======================================================
// VALIDACIÓN EN TIEMPO REAL
// ======================================================

const initializeLiveValidation = () => {
  Object.values(validationRules).forEach((rule) => {
    rule.input?.addEventListener("input", () => {
      validateField(rule.input, rule.validate);
    });

    rule.input?.addEventListener("change", () => {
      validateField(rule.input, rule.validate);
    });
  });

  areasConocimientoSelect?.addEventListener("change", validateAreas);
};

// ======================================================
// LIMPIAR
// ======================================================

const clearValidation = () => {
  form?.querySelectorAll(".is-valid, .is-invalid").forEach((input) => {
    input.classList.remove("is-valid", "is-invalid");
  });

  form?.querySelectorAll(".invalid-feedback").forEach((feedback) => {
    feedback.textContent = "";
  });
};

const showServerErrors = (error) =>
  showValidationErrors(form, error, {
    personaId: personaSelect,
    tituloTercerNivel: tituloTercerNivelInput,
    tituloCuartoNivel: tituloCuartoNivelInput,
    tipoTrabajoTitulacionId: tipoTrabajoSelect,
    areasConocimientoIds: areasConocimientoSelect,
  });

const reset = () => {
  form?.reset();

  if (perfilDocenteIdInput) {
    perfilDocenteIdInput.value = "";
  }

  if (areasConocimientoSelect) {
    Array.from(areasConocimientoSelect.options).forEach((option) => {
      option.selected = false;
    });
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

const init = (onSubmit) => {
  if (!form) return;

  initializeLiveValidation();

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (!validate()) return;

    await onSubmit?.(getData());
  });
};

export default {
  init,
  loadCatalogs,
  getData,
  setData,
  renderPersonas,
  renderTiposTrabajo,
  renderAreasConocimiento,
  setLoading,
  reset,
  validate,
  clearValidation,
  showServerErrors,
};
