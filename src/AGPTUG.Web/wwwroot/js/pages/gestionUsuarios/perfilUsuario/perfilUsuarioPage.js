// ======================================================
// IMPORTACIONES
// ======================================================

import { renderOptions, getSelectedNumericValues, renderFieldError, clearFormValidation } from "../../../components/ui/forms/formControls.js";
import perfilUsuarioFormValidation from "./perfilUsuarioFormValidation.js";
import perfilUsuarioService from "../../../services/gestionUsuarios/perfilUsuarioService.js";
import alertUI from "../../../components/ui/feedback/alert.js";
import showValidationErrors from "../../../components/ui/forms/validationErrors.js";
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

const getProfileRequest = (context) => {
  return {
    tienePerfilDocente: context.state.perfilUsuario.tienePerfilDocente === true,
    cedula: context.dom.elements.cedula.value.trim(),
    nombres: context.dom.elements.nombres.value.trim(),
    apellidos: context.dom.elements.apellidos.value.trim(),
    correoPersonal: context.dom.elements.correo.value.trim(),
    correoInstitucional: context.dom.elements.correoInstitucional.value.trim() || null,
    telefono: context.dom.elements.telefono.value.trim(),
    tituloTercerNivel: context.dom.elements.tituloTercerNivel.value.trim(),
    tituloCuartoNivel: context.dom.elements.tituloCuartoNivel.value.trim() || null,
    tipoTrabajoTitulacionId: Number(context.dom.elements.tipoTrabajoTitulacionId.value),
    areasConocimientoIds: getSelectedNumericValues(context.dom.elements.areasConocimientoIds)
  };
};

const getPasswordRequest = (context) => {
  return {
    contrasenaActual: context.dom.elements.contrasenaActual.value,
    nuevaContrasena: context.dom.elements.nuevaContrasena.value,
    confirmarContrasena: context.dom.elements.confirmarContrasena.value
  };
};

const getProfileFields = (context) => ({
  cedula: context.dom.elements.cedula,
  nombres: context.dom.elements.nombres,
  apellidos: context.dom.elements.apellidos,
  correoPersonal: context.dom.elements.correo,
  correoInstitucional: context.dom.elements.correoInstitucional,
  telefono: context.dom.elements.telefono,
  tituloTercerNivel: context.dom.elements.tituloTercerNivel,
  tituloCuartoNivel: context.dom.elements.tituloCuartoNivel,
  tipoTrabajoTitulacionId: context.dom.elements.tipoTrabajoTitulacionId,
  areasConocimientoIds: context.dom.elements.areasConocimientoIds
});

const getPasswordFields = (context) => ({
  contrasenaActual: context.dom.elements.contrasenaActual,
  nuevaContrasena: context.dom.elements.nuevaContrasena,
  confirmarContrasena: context.dom.elements.confirmarContrasena
});

const renderFieldState = (context, field, input, message) => {
  if (input.disabled || input.readOnly) return;
  renderFieldError(input, message ?? null);
  const hasValue = field === "areasConocimientoIds"
    ? getSelectedNumericValues(input).length > 0
    : Boolean(input.value.trim());
  input.classList.toggle("is-valid", !message && hasValue);
};

const validateFields = (context, fields, validation) => {
  Object.entries(fields).forEach(([field, input]) => renderFieldState(context, field, input, validation[field]));
  return Object.keys(validation).length === 0;
};

const sanitizeInput = (input, disallowed) => {
  const original = input.value;
  const sanitized = original.replace(disallowed, "");
  if (sanitized === original) return;
  const caret = input.selectionStart;
  input.value = sanitized;
  if (typeof caret === "number" && typeof input.setSelectionRange === "function") {
    const newCaret = original.slice(0, caret).replace(disallowed, "").length;
    input.setSelectionRange(newCaret, newCaret);
  }
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderProfile = (context) => {
  const tienePerfilDocente = context.state.perfilUsuario.tienePerfilDocente === true;
  context.dom.elements.seccionAcademica.classList.toggle("d-none", !tienePerfilDocente);
  ["tituloTercerNivel", "tituloCuartoNivel", "tipoTrabajoTitulacionId", "areasConocimientoIds"]
    .forEach((campo) => { context.dom.elements[campo].disabled = !tienePerfilDocente; });
  context.dom.elements.cedula.value = context.state.perfilUsuario.cedula ?? "";
  context.dom.elements.nombres.value = context.state.perfilUsuario.nombres ?? "";
  context.dom.elements.apellidos.value = context.state.perfilUsuario.apellidos ?? "";
  context.dom.elements.correo.value = context.state.perfilUsuario.correoPersonal ?? context.state.perfilUsuario.correo ?? "";
  context.dom.elements.correoInstitucional.value = context.state.perfilUsuario.correoInstitucional ?? "";
  context.dom.elements.telefono.value = context.state.perfilUsuario.telefono ?? "";
  context.dom.elements.tituloTercerNivel.value = context.state.perfilUsuario.tituloTercerNivel?.trim().toLowerCase() === "pendiente de completar"
    ? "" : context.state.perfilUsuario.tituloTercerNivel ?? "";
  context.dom.elements.tituloCuartoNivel.value = context.state.perfilUsuario.tituloCuartoNivel ?? "";
  renderTiposTrabajo(context);
  renderAreasConocimiento(context);
  clearFormValidation(context.dom.elements.formPerfil);
};

const renderTiposTrabajo = (context) => {
  const tipos = context.state.perfilUsuario.tiposTrabajosTitulacion ?? [];
  const options = tipos.map(({ id, nombre }) => ({ value: id, label: nombre }));
  renderOptions(context.dom.elements.tipoTrabajoTitulacionId, options, {
    placeholder: { label: "Seleccione un tipo" },
  });
  context.dom.elements.tipoTrabajoTitulacionId.value = context.state.perfilUsuario.tipoTrabajoTitulacionId ?? "";
};

const renderAreasConocimiento = (context) => {
  const areas = context.state.perfilUsuario.areasConocimientoDisponibles ?? [];
  const options = areas.map(({ id, nombre }) => ({ value: id, label: nombre }));
  return renderOptions(context.dom.elements.areasConocimientoIds, options, {
    selectedIds: context.state.perfilUsuario.areasConocimientoIds ?? [],
  });
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handleModuleError = (context, error, options = {}) => {
  return context.dependencies.handleError(errors.normalizeClientError(error), options);
};

const loadProfile = async (context) => {
  try {
    context.state.perfilUsuario = await context.dependencies.perfilUsuarioService.getProfile();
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
  if (!validateFields(context, getProfileFields(context), perfilUsuarioFormValidation.validateProfile(getProfileRequest(context)))) {
    return false;
  }
  try {
    const request = getProfileRequest(context);
    await context.dependencies.perfilUsuarioService.updateProfile(request);
    await context.dependencies.alertUI.success("Perfil actualizado correctamente.");
    reloaded = (await loadProfile(context))?.success !== false;
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => context.dependencies.showValidationErrors(context.dom.elements.formPerfil, error, getProfileFields(context)) });
  }
  return { success: true, reloaded };
};

const handleUpdatePassword = async (context, event) => {
  event.preventDefault();
  const request = getPasswordRequest(context);
  if (!validateFields(context, getPasswordFields(context), perfilUsuarioFormValidation.validatePassword(request))) {
    return { success: false, reason: "invalid" };
  }
  try {
    await context.dependencies.perfilUsuarioService.updatePassword(request);
    await context.dependencies.alertUI.success("Contraseña actualizada correctamente.");
    context.dom.elements.formContrasena.reset();
    clearFormValidation(context.dom.elements.formContrasena);
  }
  catch (error) {
    return context.onError(error, { renderValidation: () => context.dependencies.showValidationErrors(context.dom.elements.formContrasena, error, getPasswordFields(context)) });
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
    return context.onError(errors.normalizeClientError(error));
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
    return context.onError(errors.normalizeClientError(error));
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
  const restricted = {
    cedula: /[^0-9]/g,
    nombres: /[^\p{L}\p{M} '-]/gu,
    apellidos: /[^\p{L}\p{M} '-]/gu,
    telefono: /[^0-9]/g
  };
  for (const [fields, getValidation] of [
    [getProfileFields(context), () => perfilUsuarioFormValidation.validateProfile(getProfileRequest(context))],
    [getPasswordFields(context), () => perfilUsuarioFormValidation.validatePassword(getPasswordRequest(context))]
  ]) {
    Object.entries(fields).forEach(([field, input]) => {
      for (const eventName of ["input", "change"]) {
        input.addEventListener(eventName, async () => {
          try {
            if (eventName === "input" && restricted[field]) sanitizeInput(input, restricted[field]);
            renderFieldState(context, field, input, getValidation()[field]);
            if (field === "nuevaContrasena" && context.dom.elements.confirmarContrasena.value)
              renderFieldState(context, "confirmarContrasena", context.dom.elements.confirmarContrasena, getValidation().confirmarContrasena);
            return true;
          } catch (error) { return context.onError(errors.normalizeClientError(error)); }
        });
      }
    });
  }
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

const initializePageFlow = async (dependencies) => {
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
};

const init = async (options = {}) => {
  const dependencies = getDependencies(options);
  if (typeof dependencies.handleError !== "function")
    return { success: false, reason: "dependency" };
  try {
    const result = await initializePageFlow(dependencies);
    return result;
  }
  catch (error) {
    return dependencies.handleError(errors.normalizeClientError(error));
  }
};

export default { init };
