import cicloAcademicoService from "../../../services/gestionAcademica/cicloAcademicoService.js";

import alertUI from "../../../components/ui/alert.js";

import cicloFilter from "./ciclosAcademicosFilterComponent.js";
import cicloList from "./ciclosAcademicosListComponent.js";
import cicloForm from "./cicloAcademicoFormComponent.js";

import { MESSAGES } from "../../../constants/messages.js";

const createCicloButton = document.querySelector("#createCicloButton");

let ciclos = [];
let estados = [];

// ======================================================
// RENDERIZADO
// ======================================================

const renderCiclos = () => {
  const filteredCiclos = cicloFilter.filterCiclos(ciclos);

  cicloList.renderCiclos(filteredCiclos);
};

// ======================================================
// CARGA DE DATOS
// ======================================================

const loadCiclos = async () => {
  ciclos = await cicloAcademicoService.getAll();

  renderCiclos();
};

const loadEstados = async () => {
  estados = await cicloAcademicoService.getEstados();

  cicloFilter.renderEstados(estados);
};

// ======================================================
// CREAR
// ======================================================

const handleCreate = () => {
  cicloForm.openCreate(estados);
};

// ======================================================
// EDITAR
// ======================================================

const handleEdit = async (id) => {
  try {
    const ciclo = await cicloAcademicoService.getById(id);

    cicloForm.openEdit(ciclo, estados);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

// ======================================================
// ELIMINAR
// ======================================================

const handleDelete = async (id) => {
  const confirmed = await alertUI.confirm({
    title: "Eliminar ciclo académico",
    message:
      "¿Está seguro de eliminar este ciclo académico? " +
      "Si tiene propuestas asociadas, la eliminación no estará permitida. " +
      "Si es el ciclo vigente, se recomienda cerrarlo en lugar de eliminarlo.",
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  try {
    await cicloAcademicoService.delete(id);

    await alertUI.success(MESSAGES.SUCCESS.DELETE);

    await loadCiclos();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

// ======================================================
// GUARDAR
// ======================================================

const handleSubmit = async ({ id, request }) => {
  cicloForm.setLoading(true);

  try {
    if (id) {
      await cicloAcademicoService.update(id, request);

      await alertUI.success(MESSAGES.SUCCESS.UPDATE);
    } else {
      await cicloAcademicoService.create(request);

      await alertUI.success(MESSAGES.SUCCESS.SAVE);
    }

    cicloForm.close();

    await loadCiclos();
  } catch (error) {
    if (!cicloForm.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    cicloForm.setLoading(false);
  }
};

// ======================================================
// EVENTOS
// ======================================================

const initEvents = () => {
  cicloFilter.initEvents(renderCiclos);

  cicloList.initEvents({
    onEdit: handleEdit,
    onDelete: handleDelete,
  });

  cicloForm.init(handleSubmit);

  createCicloButton?.addEventListener("click", handleCreate);
};

// ======================================================
// INICIALIZACIÓN
// ======================================================

const init = async () => {
  try {
    initEvents();

    await loadEstados();
    await loadCiclos();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
