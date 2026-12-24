import perfilUsuarioService from "../../../services/gestionUsuarios/perfilUsuarioService.js";

import alertUI from "../../../components/ui/alert.js";
import showValidationErrors from "../../../components/ui/validationErrors.js";
import { MESSAGES } from "../../../constants/messages.js";

let perfilUsuario = null;

const elements = {
  formPerfil: document.getElementById("formPerfilUsuario"),
  formContrasena: document.getElementById("formCambiarContrasena"),

  cedula: document.getElementById("cedula"),
  nombres: document.getElementById("nombres"),
  apellidos: document.getElementById("apellidos"),
  correo: document.getElementById("correo"),
  telefono: document.getElementById("telefono"),

  tituloTercerNivel: document.getElementById("tituloTercerNivel"),
  tituloCuartoNivel: document.getElementById("tituloCuartoNivel"),
  tipoTrabajoTitulacionId: document.getElementById("tipoTrabajoTitulacionId"),
  areasConocimientoIds: document.getElementById("areasConocimientoIds"),

  contrasenaActual: document.getElementById("contrasenaActual"),
  nuevaContrasena: document.getElementById("nuevaContrasena"),
  confirmarContrasena: document.getElementById("confirmarContrasena"),
};

const getResponseData = (response) => {
  return response?.data ?? response;
};

// ==========================================
// CARGA DE INFORMACIÓN
// ==========================================

const loadProfile = async () => {
  const response = await perfilUsuarioService.getProfile();

  perfilUsuario = getResponseData(response);

  if (!perfilUsuario) {
    throw new Error("No se pudo obtener la información del perfil.");
  }

  renderProfile();
};

// ==========================================
// RENDERIZADO
// ==========================================

const renderProfile = () => {
  elements.cedula.value = perfilUsuario.cedula ?? "";
  elements.nombres.value = perfilUsuario.nombres ?? "";
  elements.apellidos.value = perfilUsuario.apellidos ?? "";
  elements.correo.value = perfilUsuario.correo ?? "";
  elements.telefono.value = perfilUsuario.telefono ?? "";

  elements.tituloTercerNivel.value = perfilUsuario.tituloTercerNivel ?? "";

  elements.tituloCuartoNivel.value = perfilUsuario.tituloCuartoNivel ?? "";

  renderTiposTrabajo();
  renderAreasConocimiento();
};

const renderTiposTrabajo = () => {
  const tipos = perfilUsuario.tiposTrabajosTitulacion ?? [];

  elements.tipoTrabajoTitulacionId.innerHTML =
    '<option value="">Seleccione un tipo</option>';

  tipos.forEach((tipo) => {
    const option = document.createElement("option");

    option.value = tipo.id;
    option.textContent = tipo.nombre;

    elements.tipoTrabajoTitulacionId.appendChild(option);
  });

  elements.tipoTrabajoTitulacionId.value =
    perfilUsuario.tipoTrabajoTitulacionId ?? "";
};

const renderAreasConocimiento = () => {
  const areas = perfilUsuario.areasConocimientoDisponibles ?? [];
  const areasSeleccionadas = perfilUsuario.areasConocimientoIds ?? [];

  elements.areasConocimientoIds.innerHTML = "";

  areas.forEach((area) => {
    const option = document.createElement("option");

    option.value = area.id;
    option.textContent = area.nombre;
    option.selected = areasSeleccionadas.includes(area.id);

    elements.areasConocimientoIds.appendChild(option);
  });
};

// ==========================================
// OBTENER INFORMACIÓN DE FORMULARIOS
// ==========================================

const getProfileRequest = () => {
  return {
    cedula: elements.cedula.value.trim(),
    nombres: elements.nombres.value.trim(),
    apellidos: elements.apellidos.value.trim(),
    correo: elements.correo.value.trim(),
    telefono: elements.telefono.value.trim(),

    tituloTercerNivel: elements.tituloTercerNivel.value.trim(),
    tituloCuartoNivel: elements.tituloCuartoNivel.value.trim() || null,

    tipoTrabajoTitulacionId: Number(elements.tipoTrabajoTitulacionId.value),

    areasConocimientoIds: Array.from(
      elements.areasConocimientoIds.selectedOptions,
    ).map((option) => Number(option.value)),
  };
};

const getPasswordRequest = () => {
  return {
    contrasenaActual: elements.contrasenaActual.value,
    nuevaContrasena: elements.nuevaContrasena.value,
    confirmarContrasena: elements.confirmarContrasena.value,
  };
};

// ==========================================
// GUARDAR PERFIL
// ==========================================

const handleUpdateProfile = async (event) => {
  event.preventDefault();

  if (!elements.formPerfil.checkValidity()) {
    elements.formPerfil.reportValidity();
    return;
  }

  try {
    const request = getProfileRequest();

    await perfilUsuarioService.updateProfile(request);

    await alertUI.success("Perfil actualizado correctamente.");

    await loadProfile();
  } catch (error) {
    if (!showValidationErrors(elements.formPerfil, error, elements)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  }
};

// ==========================================
// CAMBIAR CONTRASEÑA
// ==========================================

const handleUpdatePassword = async (event) => {
  event.preventDefault();

  if (!elements.formContrasena.checkValidity()) {
    elements.formContrasena.reportValidity();
    return;
  }

  const request = getPasswordRequest();

  if (request.nuevaContrasena !== request.confirmarContrasena) {
    await alertUI.error("La nueva contraseña y su confirmación no coinciden.");

    return;
  }

  try {
    await perfilUsuarioService.updatePassword(request);

    await alertUI.success("Contraseña actualizada correctamente.");

    elements.formContrasena.reset();
  } catch (error) {
    if (!showValidationErrors(elements.formContrasena, error, elements)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  }
};

// ==========================================
// EVENTOS
// ==========================================

const initEvents = () => {
  elements.formPerfil.addEventListener("submit", handleUpdateProfile);

  elements.formContrasena.addEventListener("submit", handleUpdatePassword);
};

// ==========================================
// INICIALIZACIÓN
// ==========================================

const init = async () => {
  try {
    initEvents();

    await loadProfile();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
