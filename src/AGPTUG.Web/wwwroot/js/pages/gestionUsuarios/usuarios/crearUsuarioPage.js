import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import rolService from "../../../services/gestionUsuarios/rolService.js";

import usuarioFormulario from "./usuarioFormComponent.js";

import alertUI from "../../../components/ui/alert.js";

import { MESSAGES } from "../../../constants/messages.js";

const handleSubmit = async (request) => {
  usuarioFormulario.setLoading(true);

  try {
    await usuarioService.create(request);

    await alertUI.success(MESSAGES.SUCCESS.SAVE);

    window.location.href = "/Usuario";
  } catch (error) {
    if (!usuarioFormulario.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    usuarioFormulario.setLoading(false);
  }
};

const loadRoles = async () => {
  const roles = await rolService.getAll();

  usuarioFormulario.renderRoles(roles);
};

const init = async () => {
  try {
    usuarioFormulario.init(handleSubmit, {
      requirePassword: true,
    });

    await loadRoles();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
