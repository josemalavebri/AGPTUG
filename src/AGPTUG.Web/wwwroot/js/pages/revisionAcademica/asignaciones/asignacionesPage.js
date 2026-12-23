import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import asignacionService from "../../../services/revisionAcademica/asignacionService.js";

import { createAsignacionListComponent } from "./asignacionesListComponent.js";

import alertUI from "../../../components/ui/alert.js";

export default {
  async init() {
    const asignacionList = createAsignacionListComponent({
      onAssign: (propuesta) => {
        window.location.href = `/Asignacion/Asignar?propuestaId=${propuesta.id}`;
      },
    });

    async function loadData() {
      try {
        const [propuestas, asignaciones] = await Promise.all([
          propuestaService.getAll(),
          asignacionService.getAll(),
        ]);

        asignacionList.setData(propuestas ?? [], asignaciones ?? []);
      } catch (error) {
        console.error("Error al cargar las propuestas:", error);

        await alertUI.error(
          "No fue posible cargar la información de las propuestas.",
        );
      }
    }

    await loadData();
  },
};
