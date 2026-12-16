import usuarioService from "../../../services/gestionAcademica/usuarios/usuarioService.js";

import alertUI from "../../../components/ui/alert.js";

import usuarioFilter from "./usuariosFilterComponent.js";
import usuarioList from "./usuariosListComponent.js";

import { MESSAGES } from "../../../constants/messages.js";

let usuarios = [];

const renderUsers = () => {
  const filteredUsers = usuarioFilter.filterUsers(usuarios);

  usuarioList.renderUsers(filteredUsers);
};

const loadUsuarios = async () => {
  usuarios = await usuarioService.getAll();

  renderUsers();
};

const handleEdit = (id) => {
  window.location.href = `/Usuario/EditarUsuario/${id}`;
};

const handleDelete = async (id) => {
  const confirmed = await alertUI.confirm({
    title: "Eliminar usuario",
    message: "¿Está seguro de eliminar este usuario?",
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  try {
    await usuarioService.delete(id);

    await alertUI.success(MESSAGES.SUCCESS.DELETE);

    await loadUsuarios();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const initEvents = () => {
  usuarioFilter.initEvents(renderUsers);

  usuarioList.initEvents({
    onEdit: handleEdit,
    onDelete: handleDelete,
  });
};

const init = async () => {
  try {
    initEvents();

    await loadUsuarios();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
