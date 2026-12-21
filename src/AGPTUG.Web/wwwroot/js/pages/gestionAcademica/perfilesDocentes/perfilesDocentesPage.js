import perfilDocenteService from "../../../services/gestionAcademica/perfilesDocentes/perfilDocenteService.js";

import alertUI from "../../../components/ui/alert.js";

import perfilDocenteFilter from "./perfilesDocentesFilterComponent.js";
import perfilDocenteList from "./perfilesDocentesListComponent.js";

import { MESSAGES } from "../../../constants/messages.js";

let perfilesDocentes = [];

// ======================================================
// RENDERIZADO
// ======================================================

const renderPerfilesDocentes = () => {
  const filteredPerfiles =
    perfilDocenteFilter.filterPerfilesDocentes(perfilesDocentes);

  perfilDocenteList.renderPerfilesDocentes(filteredPerfiles);
};

// ======================================================
// CARGAR PERFILES
// ======================================================

const loadPerfilesDocentes = async () => {
  perfilesDocentes = await perfilDocenteService.getAll();

  renderPerfilesDocentes();
};

// ======================================================
// ACCIONES
// ======================================================

const handleEdit = (id) => {
  window.location.href = `/PerfilDocente/Editar/${id}`;
};

const handleDelete = async (id) => {
  const confirmed = await alertUI.confirm({
    title: "Eliminar perfil docente",
    message: "¿Está seguro de eliminar este perfil docente?",
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  try {
    await perfilDocenteService.delete(id);

    await alertUI.success(MESSAGES.SUCCESS.DELETE);

    await loadPerfilesDocentes();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

// ======================================================
// EVENTOS
// ======================================================

const initEvents = () => {
  perfilDocenteFilter.initEvents(renderPerfilesDocentes);

  perfilDocenteList.initEvents({
    onEdit: handleEdit,
    onDelete: handleDelete,
  });
};

// ======================================================
// INICIALIZACIÓN
// ======================================================

const init = async () => {
  try {
    initEvents();

    await loadPerfilesDocentes();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
