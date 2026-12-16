import propuestaService from "../../../services/gestionAcademica/propuestas/propuestaService.js";
import asignacionService from "../../../services/revisionAcademica/asignaciones/asignacionService.js";
import usuarioService from "../../../services/gestionAcademica/usuarios/usuarioService.js";

import { createAsignacionListComponent } from "./asignacionesListComponent.js";
import { createAsignacionFormComponent } from "./asignacionFormComponent.js";

import alertUI from "../../../components/ui/alert.js";

export default {
  async init() {
    const assignmentFormElement = document.querySelector("#assignmentForm");

    const confirmationModalElement =
      document.querySelector("#confirmationModal");

    const confirmAssignmentButton =
      document.querySelector("#confirmAssignment");

    const confirmationModal = bootstrap.Modal.getOrCreateInstance(
      confirmationModalElement,
    );

    const asignacionForm = createAsignacionFormComponent();

    let pendingAssignment = null;

    const asignacionList = createAsignacionListComponent({
      onAssign: (propuesta) => {
        asignacionForm.open(propuesta);
      },
    });

    async function loadData() {
      try {
        const [propuestas, asignaciones, usuarios] = await Promise.all([
          propuestaService.getAll(),
          asignacionService.getAll(),
          usuarioService.getAll(),
        ]);

        const revisores = (usuarios ?? []).filter(
          (usuario) =>
            usuario.activo &&
            usuario.roles?.some(
              (rol) => rol.trim().toLowerCase() === "revisor",
            ),
        );

        asignacionForm.setReviewers(revisores);

        asignacionList.setData(propuestas ?? [], asignaciones ?? []);
      } catch (error) {
        console.error("Error al cargar las propuestas:", error);

        alertUI.error(
          "No fue posible cargar la información de las propuestas.",
        );
      }
    }

    function handleAssignmentSubmit(event) {
      event.preventDefault();

      if (!asignacionForm.validate()) {
        return;
      }

      pendingAssignment = asignacionForm.getFormData();

      const assignmentModalElement = document.querySelector("#assignmentModal");

      assignmentModalElement.addEventListener(
        "hidden.bs.modal",
        () => confirmationModal.show(),
        { once: true },
      );

      asignacionForm.close();
    }

    async function handleConfirmAssignment() {
      if (!pendingAssignment) {
        return;
      }

      try {
        confirmAssignmentButton.disabled = true;

        confirmAssignmentButton.innerHTML =
          '<span class="spinner-border spinner-border-sm me-1"></span> Asignando...';

        await asignacionService.create(pendingAssignment);

        confirmationModal.hide();

        pendingAssignment = null;

        await loadData();

        alertUI.success("Propuesta asignada correctamente.");
      } catch (error) {
        console.error("Error al asignar la propuesta:", error);

        alertUI.error(error.message || "No fue posible asignar la propuesta.");
      } finally {
        confirmAssignmentButton.disabled = false;
        confirmAssignmentButton.textContent = "Confirmar";
      }
    }

    function handleConfirmationHidden() {
      pendingAssignment = null;
    }

    assignmentFormElement.addEventListener("submit", handleAssignmentSubmit);

    confirmAssignmentButton.addEventListener("click", handleConfirmAssignment);

    confirmationModalElement.addEventListener(
      "hidden.bs.modal",
      handleConfirmationHidden,
    );

    await loadData();
  },
};
