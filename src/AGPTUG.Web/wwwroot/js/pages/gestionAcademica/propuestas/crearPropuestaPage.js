import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import sublineasService from "../../../services/gestionInvestigacion/sublineasInvestigacionService.js";

import { createPropuestaFormComponent } from "./propuestaFormComponent.js";

import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";

let propuestaForm = null;

// --------------------------------------------------
// CARGAR SUBLÍNEAS
// --------------------------------------------------

async function loadSublineas() {
  const sublineas = await sublineasService.getAll();
  propuestaForm.setSublineas(sublineas);
}

// --------------------------------------------------
// REGISTRAR PROPUESTA
// --------------------------------------------------

async function handleSubmit() {
  if (!propuestaForm.validate()) {
    return;
  }

  const request = propuestaForm.getFormData();

  propuestaForm.setSubmitting(true);

  try {
    await propuestaService.create(request);

    await alertUI.success("Propuesta registrada correctamente.");

    window.location.href = "/Propuesta";
  } catch (error) {
    console.error("Error al registrar propuesta:", error);

    if (!propuestaForm.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.CREATE);
    }
  } finally {
    propuestaForm.setSubmitting(false);
  }
}

// --------------------------------------------------
// EVENTOS
// --------------------------------------------------

function initEvents() {
  propuestaForm.form.addEventListener("submit", async (event) => {
    event.preventDefault();

    await handleSubmit();
  });
}

// --------------------------------------------------
// INICIALIZACIÓN
// --------------------------------------------------

async function init() {
  console.log("[CrearPropuesta] Inicializando página...");

  propuestaForm = createPropuestaFormComponent();

  if (!propuestaForm) {
    console.error("No se encontró el formulario de propuestas.");
    return;
  }

  try {
    initEvents();

    await loadSublineas();
  } catch (error) {
    console.error("Error al inicializar el formulario:", error);
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
}

export default { init };
