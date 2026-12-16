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

const propuestaForm = createPropuestaFormComponent();

const loadEstudiantes = async () => {
  const response = await estudianteService.getAll();

  const estudiantes = Array.isArray(response)
    ? response
    : (response?.data ?? []);

  propuestaForm.setStudents(
    estudiantes.filter((estudiante) => estudiante.activo),
  );
};

const loadSublineas = () => {
  propuestaForm.setSublineas(SUBLINEAS);
};

const handleSubmit = async () => {
  if (!propuestaForm.validate()) {
    return;
  }

  const request = propuestaForm.getFormData();

  propuestaForm.setSubmitting(true);

  try {
    await propuestaService.create(request);

    alertUI.success("Propuesta registrada correctamente.");

    window.location.href = "/Propuesta";
  } catch (error) {
    console.error("Error al registrar propuesta:", error);

    alertUI.error(error.userMessage ?? MESSAGES.ERROR.CREATE);
  } finally {
    propuestaForm.setSubmitting(false);
  }
};

const initEvents = () => {
  propuestaForm.form.addEventListener("submit", async (event) => {
    event.preventDefault();
    await handleSubmit();
  });
};

const init = async () => {
  if (!propuestaForm) {
    console.error("No se encontró el formulario de propuestas.");
    return;
  }

  try {
    initEvents();

    loadSublineas();

    await loadEstudiantes();
  } catch (error) {
    console.error("Error al inicializar el formulario:", error);

    alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
};

export default { init };
