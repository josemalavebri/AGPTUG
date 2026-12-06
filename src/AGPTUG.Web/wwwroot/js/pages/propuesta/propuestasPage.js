import estudianteService from "../../services/estudianteService.js";
import propuestaService from "../../services/propuestaService.js";

import { createPropuestaFormComponent } from "./propuestaFormComponent.js";
import { createPropuestaListComponent } from "./propuestaList.js";

import alertUI from "../../components/ui/alert.js";
import { MESSAGES } from "../../constants/messages.js";

const SUBLINEAS = [
  { id: 1, nombre: "Desarrollo de Software", activo: true },
  { id: 2, nombre: "Inteligencia Artificial", activo: true },
  { id: 3, nombre: "Bases de Datos", activo: true },
  { id: 4, nombre: "Redes y Telecomunicaciones", activo: true },
  { id: 5, nombre: "Ingeniería de Software", activo: true },
  { id: 6, nombre: "Seguridad Informática", activo: true },
];

export default {
  async init() {
    const propuestaForm = createPropuestaFormComponent();
    const propuestaList = createPropuestaListComponent();

    const modalElement = document.querySelector("#propuestaModal");
    const createButton = document.querySelector("#createPropuestaButton");
    const refreshButton = document.querySelector("#refreshPropuestasButton");

    if (!propuestaForm || !propuestaList || !modalElement) {
      console.error(
        "No se pudieron inicializar los componentes de propuestas.",
      );
      return;
    }

    const propuestaModal = bootstrap.Modal.getOrCreateInstance(modalElement);

    // FORMULARIO

    propuestaForm.setSublineas(SUBLINEAS);

    async function loadEstudiantes() {
      try {
        const response = await estudianteService.getAll();

        const estudiantes = Array.isArray(response)
          ? response
          : (response?.data ?? []);

        propuestaForm.setStudents(
          estudiantes.filter((estudiante) => estudiante.activo),
        );
      } catch (error) {
        console.error("Error al cargar estudiantes:", error);
        alertUI.error(error.message || MESSAGES.ERROR.LOAD);
      }
    }

    async function createPropuesta() {
      if (!propuestaForm.validate()) return;

      const request = propuestaForm.getFormData();

      propuestaForm.setSubmitting(true);

      try {
        await propuestaService.create(request);

        propuestaModal.hide();

        alertUI.success("Propuesta registrada correctamente.");

        await loadPropuestas();
      } catch (error) {
        console.error("Error al registrar propuesta:", error);
        alertUI.error(error.message || MESSAGES.ERROR.CREATE);
      } finally {
        propuestaForm.setSubmitting(false);
      }
    }

    propuestaForm.form.addEventListener("submit", async (event) => {
      event.preventDefault();
      await createPropuesta();
    });

    createButton?.addEventListener("click", () => {
      propuestaModal.show();
    });

    modalElement.addEventListener("hidden.bs.modal", () => {
      propuestaForm.close();
    });

    // LISTADO

    async function loadPropuestas() {
      propuestaList.showMessage("Cargando propuestas...");

      try {
        const response = await propuestaService.getAll();

        const propuestas = Array.isArray(response)
          ? response
          : (response?.data ?? []);

        propuestaList.render(propuestas);
      } catch (error) {
        console.error("Error al cargar propuestas:", error);

        propuestaList.showMessage("No fue posible cargar las propuestas.");

        alertUI.error(error.message || MESSAGES.ERROR.LOAD);
      }
    }

    // ACCIONES

    refreshButton?.addEventListener("click", loadPropuestas);

    // INICIALIZACIÓN

    await Promise.all([loadEstudiantes(), loadPropuestas()]);
  },
};
