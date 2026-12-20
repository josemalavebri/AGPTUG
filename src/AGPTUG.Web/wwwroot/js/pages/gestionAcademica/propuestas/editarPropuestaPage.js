import estudianteService from "../../../services/gestionAcademica/estudiantes/estudianteService.js";
import propuestaService from "../../../services/gestionAcademica/propuestas/propuestaService.js";

import { createPropuestaFormComponent } from "./propuestaFormComponent.js";

import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";

const SUBLINEAS = [
  { id: 1, nombre: "Desarrollo de Software", activo: true },
  { id: 2, nombre: "Inteligencia Artificial", activo: true },
  { id: 3, nombre: "Bases de Datos", activo: true },
  { id: 4, nombre: "Redes y Telecomunicaciones", activo: true },
  { id: 5, nombre: "Ingeniería de Software", activo: true },
  { id: 6, nombre: "Seguridad Informática", activo: true },
];

const propuestaForm = createPropuestaFormComponent({ mode: "edit" });

const app = document.querySelector("#app");

const propuestaId = Number(app?.dataset.propuestaId);

let propuestaActual = null;

function getData(response) {
  return response?.data ?? response;
}

async function loadEstudiantes() {
  const response = await estudianteService.getAll();

  const estudiantes = Array.isArray(response)
    ? response
    : (response?.data ?? []);

  propuestaForm.setStudents(
    estudiantes.filter((estudiante) => estudiante.activo === true),
  );
}

function loadSublineas() {
  propuestaForm.setSublineas(SUBLINEAS);
}

function populateForm(propuesta) {
  // Esta asignación presupone que el GET devuelve estos campos
  // en el nivel principal de la propuesta.
  const form = propuestaForm.form;

  const setValue = (selector, value) => {
    const element = form.querySelector(selector);
    if (element) element.value = value ?? "";
  };

  const setChecked = (selector, value) => {
    const element = form.querySelector(selector);
    if (element) element.checked = Boolean(value);
  };

  const participantes = propuesta.participantes ?? [];

  setValue(
    "#estudiante1",
    participantes[0]?.estudianteId ?? participantes[0]?.id,
  );
  setValue(
    "#estudiante2",
    participantes[1]?.estudianteId ?? participantes[1]?.id,
  );

  setValue("#sublineaInvestigacion", propuesta.sublineaInvestigacionId);

  setValue("#propuestaTitulo", propuesta.titulo);
  setValue("#objetivoGeneral", propuesta.objetivoGeneral);
  setValue("#objetivosEspecificos", propuesta.objetivosEspecificos);
  setValue("#alcance", propuesta.alcance);

  setChecked("#tieneDocenteAuspiciante", propuesta.tieneDocenteAuspiciante);

  setValue("#docenteAuspicia", propuesta.docenteAuspicia);

  setChecked("#esProyectoFci", propuesta.esProyectoFci);
  setValue("#nombreFci", propuesta.nombreFci);

  setChecked("#esPiloto", propuesta.esPiloto);
  setValue("#pilotoAnterior", propuesta.pilotoId);

  form.dispatchEvent(new Event("change", { bubbles: true }));
}

async function loadPropuesta() {
  const response = await propuestaService.getById(propuestaId);

  propuestaActual = getData(response);

  if (!propuestaActual) {
    throw new Error("No se encontró la propuesta solicitada.");
  }

  populateForm(propuestaActual);
}

async function handleSubmit() {
  if (!propuestaForm.validate()) return;

  const request = propuestaForm.getFormData();

  propuestaForm.setSubmitting(true);

  try {
    await propuestaService.update(propuestaId, request);

    alertUI.success("Propuesta actualizada correctamente.");

    window.location.href = "/Propuesta";
  } catch (error) {
    console.error("Error al actualizar la propuesta:", error);

    alertUI.error(error.userMessage ?? MESSAGES.ERROR.UPDATE);
  } finally {
    propuestaForm.setSubmitting(false);
  }
}

function initEvents() {
  propuestaForm.form.addEventListener("submit", async (event) => {
    event.preventDefault();

    await handleSubmit();
  });
}

async function init() {
  if (!propuestaForm) return;

  if (!Number.isInteger(propuestaId) || propuestaId <= 0) {
    alertUI.error("El identificador de la propuesta no es válido.");
    return;
  }

  try {
    initEvents();

    loadSublineas();

    await loadEstudiantes();

    await loadPropuesta();
  } catch (error) {
    console.error("Error al inicializar la edición:", error);

    alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
}

export default { init };
