// Archivo: usuariosPage.js

import usuarioService from "../../services/usuarioService.js";
import rolService from "../../services/rolService.js";

import alertUI from "../../components/ui/alert.js";

import usuarioFilter from "./usuarioFilterComponent.js";
import usuarioList from "./usuarioListComponent.js";
import usuarioForm from "./usuarioFormComponent.js";

import { MESSAGES } from "../../constants/messages.js";

const createUsuarioButton = document.querySelector("#createUsuarioButton");

let usuarios = [];
let roles = [];

const renderUsers = () => {
  const filteredUsers = usuarioFilter.filterUsers(usuarios);

  usuarioList.renderUsers(filteredUsers);
};

const loadUsuarios = async () => {
  usuarios = await usuarioService.getAll();

  renderUsers();
};

const loadRoles = async () => {
  roles = await rolService.getAll();
};

const handleCreate = () => {
  usuarioForm.openCreate(roles);
};

const handleEdit = async (id) => {
  try {
    const usuario = await usuarioService.getById(id);

    usuarioForm.openEdit(usuario, roles);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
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

const handleSubmit = async ({ id, request }) => {
  usuarioForm.setLoading(true);

  try {
    if (id) {
      await usuarioService.update(id, request);

      await alertUI.success(MESSAGES.SUCCESS.UPDATE);
    } else {
      await usuarioService.create(request);

      await alertUI.success(MESSAGES.SUCCESS.SAVE);
    }

    usuarioForm.close();

    await loadUsuarios();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  } finally {
    usuarioForm.setLoading(false);
  }
};

const initEvents = () => {
  usuarioFilter.initEvents(renderUsers);

  usuarioList.initEvents({
    onEdit: handleEdit,
    onDelete: handleDelete,
  });

  usuarioForm.init(handleSubmit);

  createUsuarioButton?.addEventListener("click", handleCreate);
};

const init = async () => {
  try {
    initEvents();

    await loadRoles();
    await loadUsuarios();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
