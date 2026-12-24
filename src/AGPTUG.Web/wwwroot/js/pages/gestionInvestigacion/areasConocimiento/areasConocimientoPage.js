import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";
import areasService from "../../../services/gestionInvestigacion/areasConocimientoService.js";
import areasFilter from "./areasConocimientoFilterComponent.js";
import areasList from "./areasConocimientoListComponent.js";
import areaForm from "./areaConocimientoFormComponent.js";

const createAreaButton = document.querySelector("#createAreaButton");

let areas = [];

const renderAreas = () => {
  areasList.renderAreas(areasFilter.filterAreas(areas));
};

const loadAreas = async () => {
  areas = await areasService.getAll();
  renderAreas();
};

const handleCreate = () => {
  areaForm.openCreate();
};

const handleEdit = (id) => {
  const area = areas.find((item) => item.id === id);
  if (area) areaForm.openEdit(area);
};

const handleDelete = async (id) => {
  const area = areas.find((item) => item.id === id);
  if (!area) return;

  const confirmed = await alertUI.confirm({
    title: "Eliminar área de conocimiento",
    message: `¿Desea eliminar el área "${area.nombre}"?`,
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });
  if (!confirmed) return;

  try {
    await areasService.delete(id);
    await loadAreas();
    await alertUI.success(MESSAGES.SUCCESS.DELETE);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleSubmit = async ({ id, request }) => {
  areaForm.setLoading(true);

  try {
    if (id) {
      await areasService.update(id, request);
      await alertUI.success(MESSAGES.SUCCESS.UPDATE);
    } else {
      await areasService.create(request);
      await alertUI.success(MESSAGES.SUCCESS.SAVE);
    }

    areaForm.close();
    await loadAreas();
  } catch (error) {
    if (!areaForm.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    areaForm.setLoading(false);
  }
};

const init = async () => {
  if (
    !document.querySelector("#areasTableBody") ||
    !document.querySelector("#areaForm")
  ) {
    return;
  }

  try {
    areasFilter.initEvents(renderAreas);
    areasList.initEvents({ onEdit: handleEdit, onDelete: handleDelete });
    areaForm.init(handleSubmit);
    createAreaButton?.addEventListener("click", handleCreate);
    await loadAreas();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
};

export default { init };
