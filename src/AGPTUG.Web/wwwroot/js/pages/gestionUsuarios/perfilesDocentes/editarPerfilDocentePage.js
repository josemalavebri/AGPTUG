import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";

import perfilDocenteForm from "./perfilDocenteFormComponent.js";

import alertUI from "../../../components/ui/alert.js";

import { MESSAGES } from "../../../constants/messages.js";

const app = document.querySelector("#app");

const perfilDocenteId = Number(app?.dataset.perfilDocenteId);

// ======================================================
// ACTUALIZAR
// ======================================================
const handleSubmit = async (request) => {
  perfilDocenteForm.setLoading(true);

  try {
    const { personaId, ...updateRequest } = request;

    await perfilDocenteService.update(perfilDocenteId, updateRequest);

    await alertUI.success(MESSAGES.SUCCESS.UPDATE);

    window.location.href = "/PerfilDocente";
  } catch (error) {
    if (!perfilDocenteForm.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    perfilDocenteForm.setLoading(false);
  }
};

// ======================================================
// CARGAR PERFIL
// ======================================================

const loadPerfilDocente = async () => {
  if (!Number.isInteger(perfilDocenteId) || perfilDocenteId <= 0) {
    throw new Error("El identificador del perfil docente no es válido.");
  }

  const perfil = await perfilDocenteService.getById(perfilDocenteId);

  if (!perfil) {
    throw new Error("No se encontró el perfil docente.");
  }

  perfilDocenteForm.setData(perfil);
};

// ======================================================
// INICIALIZACIÓN
// ======================================================

const init = async () => {
  try {
    perfilDocenteForm.init(handleSubmit);

    await perfilDocenteForm.loadCatalogs();

    await loadPerfilDocente();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
