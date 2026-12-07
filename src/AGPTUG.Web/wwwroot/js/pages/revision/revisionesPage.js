import revisionService from "../../services/revisionService.js";

import alertUI from "../../components/ui/alert.js";

import revisionFilter from "./revisionFilterComponent.js";
import revisionList from "./revisionListComponent.js";

import { MESSAGES } from "../../constants/messages.js";

let revisiones = [];

const renderRevisions = () => {
  const filteredRevisions = revisionFilter.filterRevisions(revisiones);

  revisionList.render(filteredRevisions);
};

const loadRevisiones = async () => {
  const response = await revisionService.getAll();

  if (!Array.isArray(response)) {
    throw new TypeError("La API no devolvió una lista válida de revisiones.");
  }

  revisiones = response;

  renderRevisions();
};

const initEvents = () => {
  revisionFilter.initEvents(renderRevisions);
};

const init = async () => {
  try {
    initEvents();

    await loadRevisiones();
  } catch (error) {
    console.error("Error al cargar las revisiones:", error);

    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
