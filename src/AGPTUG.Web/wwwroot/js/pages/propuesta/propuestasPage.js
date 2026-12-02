import estudianteService from "../../services/estudianteService.js";
import propuestaService from "../../services/propuestaService.js";

import { createPropuestaFormComponent } from "./propuestaFormComponent.js";

import alertUI from "../../components/ui/alert.js";
import { MESSAGES } from "../../constants/messages.js";

export default {
  async init() {
    const propuestaForm = createPropuestaFormComponent();

    async function loadEstudiantes() {
      try {
        const estudiantes = await estudianteService.getAll();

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

        propuestaForm.reset();

        alertUI.success("Propuesta registrada correctamente.");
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

    document
      .querySelector("#resetPropuestaButton")
      .addEventListener("click", () => {
        propuestaForm.reset();
      });

    await loadEstudiantes();
  },
};
