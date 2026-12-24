import estudianteService from "../../../services/gestionAcademica/estudianteService.js";

import { createEstudianteListComponent } from "./estudiantesListComponent.js";
import { createEstudianteFormComponent } from "./estudianteFormComponent.js";
import { createEstudianteFilterComponent } from "./estudiantesFilterComponent.js";

import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";

export default {
  async init() {
    const estudianteList = createEstudianteListComponent();
    const estudianteForm = createEstudianteFormComponent();

    const carreras = [
      { id: 1, nombre: "Sistemas" },
      { id: 2, nombre: "Software" },
    ];

    estudianteForm.setCarreras(carreras);

    let estudiantes = [];

    // ==========================================
    // RENDERIZADO
    // ==========================================

    function renderEstudiantes(data = estudiantes) {
      estudianteList.render(data);
      estudianteList.setCount(estudiantes.length);
    }

    // ==========================================
    // CARGA DE ESTUDIANTES
    // ==========================================

    async function loadEstudiantes() {
      estudianteList.renderLoading();

      try {
        estudiantes = (await estudianteService.getAll()) ?? [];

        renderEstudiantes();
      } catch (error) {
        console.error("Error al cargar estudiantes:", error);

        estudiantes = [];

        estudianteList.render([]);
        estudianteList.setCount(0);

        await alertUI.error(error.message || MESSAGES.ERROR.LOAD);
      }
    }

    // ==========================================
    // CREAR ESTUDIANTE
    // ==========================================

    async function createEstudiante() {
      if (!estudianteForm.validate()) return;

      const request = estudianteForm.getFormData();

      estudianteForm.setSubmitting(true);

      try {
        await estudianteService.create(request);

        estudianteForm.close();

        await loadEstudiantes();

        await alertUI.success("Estudiante registrado correctamente.");
      } catch (error) {
        console.error("Error al registrar estudiante:", error);

        if (!estudianteForm.showServerErrors(error)) {
          await alertUI.error(error.userMessage ?? MESSAGES.ERROR.CREATE);
        }
      } finally {
        estudianteForm.setSubmitting(false);
      }
    }

    // ==========================================
    // EDITAR ESTUDIANTE
    // ==========================================

    async function editEstudiante(id) {
      try {
        const estudiante = await estudianteService.getById(id);

        if (!estudiante) {
          await alertUI.error("No se encontró el estudiante.");
          return;
        }

        estudianteForm.openEdit(estudiante);
      } catch (error) {
        console.error("Error al consultar estudiante:", error);

        await alertUI.error(error.message || MESSAGES.ERROR.LOAD);
      }
    }

    async function updateEstudiante() {
      if (!estudianteForm.validate()) return;

      const id = estudianteForm.getId();

      if (!id) return;

      const request = estudianteForm.getFormData();

      estudianteForm.setSubmitting(true);

      try {
        await estudianteService.update(id, request);

        estudianteForm.close();

        await loadEstudiantes();

        await alertUI.success("Estudiante actualizado correctamente.");
      } catch (error) {
        console.error("Error al actualizar estudiante:", error);

        if (!estudianteForm.showServerErrors(error)) {
          await alertUI.error(error.userMessage ?? MESSAGES.ERROR.UPDATE);
        }
      } finally {
        estudianteForm.setSubmitting(false);
      }
    }

    // ==========================================
    // ELIMINAR ESTUDIANTE
    // ==========================================

    async function deleteEstudiante(id) {
      const estudiante = estudiantes.find((item) => item.id === id);

      const confirmed = await alertUI.confirm(
        `¿Deseas eliminar a ${estudiante?.nombres ?? "este estudiante"}?`,
      );

      if (!confirmed) return;

      try {
        await estudianteService.delete(id);

        await loadEstudiantes();

        await alertUI.success("Estudiante eliminado correctamente.");
      } catch (error) {
        console.error("Error al eliminar estudiante:", error);

        await alertUI.error(error.message || MESSAGES.ERROR.DELETE);
      }
    }

    // ==========================================
    // EVENTOS
    // ==========================================

    document
      .querySelector("#createEstudianteButton")
      .addEventListener("click", () => {
        estudianteForm.openCreate();
      });

    document
      .querySelector("#resetFiltersButton")
      .addEventListener("click", () => {
        estudianteFilter.reset();
        renderEstudiantes();
      });

    estudianteForm.form.addEventListener("submit", async (event) => {
      event.preventDefault();

      if (estudianteForm.getId()) {
        await updateEstudiante();
      } else {
        await createEstudiante();
      }
    });

    estudianteList.bindEvents(editEstudiante, deleteEstudiante);

    const estudianteFilter = createEstudianteFilterComponent(renderEstudiantes);

    estudianteFilter.bindEvents(() => estudiantes);

    // ==========================================
    // INICIALIZACIÓN
    // ==========================================

    await loadEstudiantes();
  },
};
