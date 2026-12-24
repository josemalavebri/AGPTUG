import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import lineasService from "../../../services/gestionInvestigacion/lineasInvestigacionService.js";
import sublineasService from "../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import lineasFilter from "./lineasInvestigacionFilterComponent.js";
import lineasList from "./lineasInvestigacionListComponent.js";
import lineaForm from "./lineaInvestigacionFormComponent.js";
import sublineaForm from "./sublineaInvestigacionFormComponent.js";

const createLineaButton = document.querySelector("#createLineaButton");
const createSublineaButton = document.querySelector("#createSublineaButton");

let lineas = [];
const sublineasCache = new Map();

const renderLineas = () => {
  lineasList.renderLineas(lineasFilter.filterLineas(lineas), sublineasCache);
};

const loadLineas = async () => {
  lineas = await lineasService.getAll();
  renderLineas();
};

const loadSublineas = async (lineaId) => {
  const sublineas = await sublineasService.getByLineaId(lineaId);
  sublineasCache.set(Number(lineaId), sublineas);

  const linea = lineas.find((item) => item.id === Number(lineaId));
  if (linea) {
    linea.totalSublineas = sublineas.length;
    lineasList.renderSublineas(linea, sublineas);
  }
};

const handleToggleSublineas = async (lineaId) => {
  if (sublineasCache.has(lineaId)) return;

  try {
    await loadSublineas(lineaId);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleCreateLinea = () => {
  lineaForm.openCreate();
};

const handleEditLinea = async (id) => {
  try {
    const linea = await lineasService.getById(id);
    lineaForm.openEdit(linea);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleDeleteLinea = async (id) => {
  const linea = lineas.find((item) => item.id === id);
  const confirmed = await alertUI.confirm({
    title: "Eliminar línea",
    message: `¿Desea eliminar la línea "${linea?.nombre ?? ""}"?`,
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });
  if (!confirmed) return;

  try {
    await lineasService.delete(id);
    await loadLineas();
    await alertUI.success(MESSAGES.SUCCESS.DELETE);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleCreateSublinea = () => {
  sublineaForm.openCreate(lineas);
};

const handleEditSublinea = async (id) => {
  try {
    const sublinea = await sublineasService.getById(id);
    sublineaForm.openEdit(sublinea, lineas);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleDeleteSublinea = async (id) => {
  const sublinea = [...sublineasCache.values()]
    .flat()
    .find((item) => item.id === id);
  const confirmed = await alertUI.confirm({
    title: "Eliminar sublínea",
    message: `¿Desea eliminar la sublínea "${sublinea?.nombre ?? ""}"?`,
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });
  if (!confirmed) return;

  try {
    await sublineasService.delete(id);
    sublineasCache.clear();
    await loadLineas();
    await alertUI.success(MESSAGES.SUCCESS.DELETE);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleSaveLinea = async ({ id, request }) => {
  lineaForm.setLoading(true);

  try {
    if (id) {
      await lineasService.update(id, request);
      await alertUI.success(MESSAGES.SUCCESS.UPDATE);
    } else {
      await lineasService.create(request);
      await alertUI.success(MESSAGES.SUCCESS.SAVE);
    }

    sublineasCache.clear();
    lineaForm.close();
    await loadLineas();
  } catch (error) {
    if (!lineaForm.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    lineaForm.setLoading(false);
  }
};

const handleSaveSublinea = async ({ id, request }) => {
  sublineaForm.setLoading(true);

  try {
    if (id) {
      await sublineasService.update(id, request);
      await alertUI.success(MESSAGES.SUCCESS.UPDATE);
    } else {
      await sublineasService.create(request);
      await alertUI.success(MESSAGES.SUCCESS.SAVE);
    }

    sublineasCache.clear();
    sublineaForm.close();
    await loadLineas();
  } catch (error) {
    if (!sublineaForm.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    sublineaForm.setLoading(false);
  }
};

const init = async () => {
  if (
    !document.querySelector("#lineasTableBody") ||
    !document.querySelector("#lineaForm") ||
    !document.querySelector("#sublineaForm")
  ) {
    return;
  }

  try {
    lineasFilter.initEvents(renderLineas);
    lineasList.initEvents({
      onToggleSublineas: handleToggleSublineas,
      onEdit: handleEditLinea,
      onDelete: handleDeleteLinea,
      onEditSublinea: handleEditSublinea,
      onDeleteSublinea: handleDeleteSublinea,
    });
    lineaForm.init(handleSaveLinea);
    sublineaForm.init(handleSaveSublinea);
    createLineaButton?.addEventListener("click", handleCreateLinea);
    createSublineaButton?.addEventListener("click", handleCreateSublinea);
    await loadLineas();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
};

export default { init };
