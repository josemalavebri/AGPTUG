// ======================================================
// IMPORTACIONES
// ======================================================

import perfilUsuarioService from "../../../services/gestionUsuarios/perfilUsuarioService.js";
import alertUI from "../../../components/ui/alert.js";
import showValidationErrors from "../../../components/ui/validationErrors.js";
import { MESSAGES } from "../../../constants/messages.js";
import pageDom from "./perfilUsuarioDom.js";
import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const getDependencies = (options) => {
  const browser = options.browser ?? globalThis.window;
  return {
    root: options.root ?? browser?.document,
    browser,
    bootstrap: options.bootstrap ?? browser?.bootstrap,
    handleError: options.handleError,
    perfilUsuarioService: options.perfilUsuarioService ?? perfilUsuarioService,
    alertUI: options.alertUI ?? alertUI,
    showValidationErrors: options.showValidationErrors ?? showValidationErrors,
    MESSAGES: options.MESSAGES ?? MESSAGES
  };
};

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: { pendingSubmissions: new Set() }, components: {} };
};

const initializeState = (context) => {
  context.state.perfilUsuario = null;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && (dom.elements && Object.values(dom.elements).every(Boolean)) && dom.appRoot);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getResponseData = (context, response) => {
  return response?.data ?? response;
};

const getProfileRequest = (context) => {
  return {
    cedula: context.dom.elements.cedula.value.trim(),
    nombres: context.dom.elements.nombres.value.trim(),
    apellidos: context.dom.elements.apellidos.value.trim(),
    correo: context.dom.elements.correo.value.trim(),
    telefono: context.dom.elements.telefono.value.trim(),
    tituloTercerNivel: context.dom.elements.tituloTercerNivel.value.trim(),
    tituloCuartoNivel: context.dom.elements.tituloCuartoNivel.value.trim() || null,
    tipoTrabajoTitulacionId: Number(context.dom.elements.tipoTrabajoTitulacionId.value),
    areasConocimientoIds: Array.from(context.dom.elements.areasConocimientoIds.selectedOptions).map((option) => Number(option.value))
  };
};

const getPasswordRequest = (context) => {
  return {
    contrasenaActual: context.dom.elements.contrasenaActual.value,
    nuevaContrasena: context.dom.elements.nuevaContrasena.value,
    confirmarContrasena: context.dom.elements.confirmarContrasena.value
  };
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderProfile = (context) => {
  context.dom.elements.cedula.value = context.state.perfilUsuario.cedula ?? "";
  context.dom.elements.nombres.value = context.state.perfilUsuario.nombres ?? "";
  context.dom.elements.apellidos.value = context.state.perfilUsuario.apellidos ?? "";
  context.dom.elements.correo.value = context.state.perfilUsuario.correo ?? "";
  context.dom.elements.telefono.value = context.state.perfilUsuario.telefono ?? "";
  context.dom.elements.tituloTercerNivel.value = context.state.perfilUsuario.tituloTercerNivel ?? "";
  context.dom.elements.tituloCuartoNivel.value = context.state.perfilUsuario.tituloCuartoNivel ?? "";
  renderTiposTrabajo(context);
  renderAreasConocimiento(context);
};

const renderTiposTrabajo = (context) => {
  const tipos = context.state.perfilUsuario.tiposTrabajosTitulacion ?? [];
  context.dom.elements.tipoTrabajoTitulacionId.innerHTML = "<option value=\"\">Seleccione un tipo</option>";
  tipos.forEach((tipo) => {
    const option = context.dependencies.root.createElement("option");
    option.value = tipo.id;
    option.textContent = tipo.nombre;
    context.dom.elements.tipoTrabajoTitulacionId.appendChild(option);
  });
  context.dom.elements.tipoTrabajoTitulacionId.value = context.state.perfilUsuario.tipoTrabajoTitulacionId ?? "";
};

const renderAreasConocimiento = (context) => {
  const areas = context.state.perfilUsuario.areasConocimientoDisponibles ?? [];
  const areasSeleccionadas = context.state.perfilUsuario.areasConocimientoIds ?? [];
  context.dom.elements.areasConocimientoIds.innerHTML = "";
  areas.forEach((area) => {
    const option = context.dependencies.root.createElement("option");
    option.value = area.id;
    option.textContent = area.nombre;
    option.selected = areasSeleccionadas.includes(area.id);
    context.dom.elements.areasConocimientoIds.appendChild(option);
  });
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(error?.code || error?.status ? error : errors.createClientError(error), options);
};

const loadProfile = async (context) => {
  try {
    const response = await context.dependencies.perfilUsuarioService.getProfile();
    context.state.perfilUsuario = getResponseData(context, response);
    if (!context.state.perfilUsuario) {
      throw new Error("No se pudo obtener la información del perfil.");
    }
    renderProfile(context);
    return { success: true };
  }
  catch (error) {
    return context.onError(error);
  }
};

const handleUpdateProfile = async (context, event) => {
  let reloaded = true;
  event.preventDefault();
  if (!context.dom.elements.formPerfil.checkValidity()) {
    context.dom.elements.formPerfil.reportValidity();
    return false;
  }
  try {
    const request = getProfileRequest(context);
    await context.dependencies.perfilUsuarioService.updateProfile(request);
    await context.dependencies.alertUI.success("Perfil actualizado correctamente.");
    reloaded = (await loadProfile(context))?.success !== false;
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => context.dependencies.showValidationErrors(context.dom.elements.formPerfil, error, context.dom.elements) });
  }
  return { success: true, reloaded };
};

const handleUpdatePassword = async (context, event) => {
  event.preventDefault();
  context.dom.elements.confirmarContrasena.setCustomValidity("");
  if (!context.dom.elements.formContrasena.checkValidity()) {
    context.dom.elements.formContrasena.reportValidity();
    return false;
  }
  const request = getPasswordRequest(context);
  if (request.nuevaContrasena !== request.confirmarContrasena) {
    context.dom.elements.confirmarContrasena.setCustomValidity("Las contraseñas no coinciden.");
    context.dom.elements.confirmarContrasena.reportValidity();
    return { success: false, reason: "invalid" };
  }
  try {
    await context.dependencies.perfilUsuarioService.updatePassword(request);
    await context.dependencies.alertUI.success("Contraseña actualizada correctamente.");
    context.dom.elements.formContrasena.reset();
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => context.dependencies.showValidationErrors(context.dom.elements.formContrasena, error, context.dom.elements) });
  }
  return { success: true };
};

const handleFormPerfilSubmit = async (context, ...args) => {
  if (context.state.pendingSubmissions.has("handleFormPerfilSubmit")) {
    args[0].preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormPerfilSubmit");
  try {
    return await handleUpdateProfile(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
  finally {
    context.state.pendingSubmissions.delete("handleFormPerfilSubmit");
  }
};

const handleFormContrasenaSubmit = async (context, ...args) => {
  if (context.state.pendingSubmissions.has("handleFormContrasenaSubmit")) {
    args[0].preventDefault();
    return { success: false, reason: "busy" };
  }
  context.state.pendingSubmissions.add("handleFormContrasenaSubmit");
  try {
    return await handleUpdatePassword(context, ...args);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
  finally {
    context.state.pendingSubmissions.delete("handleFormContrasenaSubmit");
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  initFormPerfilSubmitEvent(context);
  initFormContrasenaSubmitEvent(context);
  return true;
};

const initFormPerfilSubmitEvent = (context) => {
  context.dom.elements.formPerfil.addEventListener("submit", handleFormPerfilSubmit.bind(null, context));
  return true;
};

const initFormContrasenaSubmitEvent = (context) => {
  context.dom.elements.formContrasena.addEventListener("submit", handleFormContrasenaSubmit.bind(null, context));
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializePage = async (context) => {
  initEvents(context);
  return await loadProfile(context);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const dom = pageDom.initPerfilUsuarioPageDom(dependencies.root);
    if (!validateDom(dom))
      return { success: false, reason: "dom" };
    const context = createContext(dom, dependencies, dependencies.handleError);
    context.onError = handleModuleError.bind(null, context);
    initializeState(context);
    const result = await initializePage(context);
    if (result === false || result === null)
      return { success: false, reason: "initialization" };
    else if (result?.success === false)
      return result;
    return { success: true };
  }
  catch (error) {
    return dependencies.handleError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};

export default { init };
