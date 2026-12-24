import perfilDocenteService from "../../../services/gestionUsuarios/perfilDocenteService.js";

import perfilDocenteForm from "./perfilDocenteFormComponent.js";

import alertUI from "../../../components/ui/alert.js";

import { MESSAGES } from "../../../constants/messages.js";

// ======================================================
// CREAR
// ======================================================

const handleSubmit = async (request) => {
  perfilDocenteForm.setLoading(true);

  try {
    await perfilDocenteService.create(request);

    await alertUI.success(MESSAGES.SUCCESS.SAVE);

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
// INICIALIZACIÓN
// ======================================================

const init = async () => {
  try {
    perfilDocenteForm.init(handleSubmit);

    await perfilDocenteForm.loadCatalogs({
      personas: true,
    });
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
