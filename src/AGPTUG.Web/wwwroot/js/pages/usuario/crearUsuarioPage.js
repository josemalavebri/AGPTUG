import usuarioService from "../../services/usuarioService.js";
import rolService from "../../services/rolService.js";

import alertUI from "../../components/ui/alert.js";

import usuarioForm from "./usuarioFormComponent.js";

import { MESSAGES } from "../../constants/messages.js";

const init = async () => {
  try {
    usuarioForm.init(handleSubmit);

    await loadRoles();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const loadRoles = async () => {
  const roles = await rolService.getAll();

  usuarioForm.renderRoles?.(roles);
};

const handleSubmit = async (request) => {
  usuarioForm.setLoading(true);

  try {
    await usuarioService.create(request);

    await alertUI.success(MESSAGES.SUCCESS.SAVE);

    window.location.href = "/Usuario";
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  } finally {
    usuarioForm.setLoading(false);
  }
};

export default {
  init,
};
