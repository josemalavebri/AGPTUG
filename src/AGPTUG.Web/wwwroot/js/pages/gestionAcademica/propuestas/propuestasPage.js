import propuestaService from "../../../services/gestionAcademica/propuestas/propuestaService.js";
import { createPropuestaListComponent } from "./propuestasListComponent.js";
import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";

const propuestaList = createPropuestaListComponent();

const loadPropuestas = async () => {
  try {
    const response = await propuestaService.getAll();
    const propuestas = Array.isArray(response)
      ? response
      : (response?.data ?? []);

    propuestaList.render(propuestas);
  } catch (error) {
    console.error("Error al cargar propuestas:", error);

    alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
};

const initEvents = () => {
  const refreshButton = document.querySelector("#refreshPropuestasButton");

  refreshButton?.addEventListener("click", loadPropuestas);
};

const init = async () => {
  if (!propuestaList) {
    console.error("No se pudo inicializar el listado de propuestas.");
    return;
  }

  initEvents();
  await loadPropuestas();
};

export default { init };
