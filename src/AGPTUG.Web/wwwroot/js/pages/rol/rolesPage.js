import rolService from "../../services/rolService.js";
import alertUI from "../../components/ui/alert.js";
import rolFilter from "./rolFilterComponent.js";
import rolList from "./rolListComponent.js";
import rolForm from "./rolFormComponent.js";
import { MESSAGES } from "../../constants/messages.js";

const createRolButton = document.querySelector("#createRolButton");

let roles = [];

const renderRoles = () => {
  const filteredRoles = rolFilter.filterRoles(roles);
  rolList.renderRoles(filteredRoles);
};

const loadRoles = async () => {
  roles = (await rolService.getAll()) ?? [];
  renderRoles();
};

const handleCreate = () => {
  rolForm.openCreate();
};

const handleEdit = async (id) => {
  try {
    const rol = await rolService.getById(id);
    rolForm.openEdit(rol);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleDelete = async (id) => {
  const confirmed = await alertUI.confirm({
    title: "Eliminar rol",
    message: "¿Está seguro de eliminar este rol?",
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  try {
    await rolService.delete(id);

    await alertUI.toast(MESSAGES.SUCCESS.DELETE);
    await loadRoles();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const handleSubmit = async ({ id, request }) => {
  rolForm.setLoading(true);

  try {
    if (id) {
      await rolService.update(id, request);
      await alertUI.toast(MESSAGES.SUCCESS.UPDATE);
    } else {
      await rolService.create(request);
      await alertUI.toast(MESSAGES.SUCCESS.SAVE);
    }

    rolForm.close();
    await loadRoles();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  } finally {
    rolForm.setLoading(false);
  }
};

const initEvents = () => {
  rolFilter.initEvents(renderRoles);

  rolList.initEvents({
    onEdit: handleEdit,
    onDelete: handleDelete,
  });

  rolForm.init(handleSubmit);

  createRolButton?.addEventListener("click", handleCreate);
};

const init = async () => {
  try {
    initEvents();
    await loadRoles();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default { init };
