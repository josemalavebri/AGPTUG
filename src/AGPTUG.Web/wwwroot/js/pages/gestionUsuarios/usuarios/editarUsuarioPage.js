import usuarioService from "../../../services/gestionUsuarios/usuarioService.js";
import rolService from "../../../services/gestionUsuarios/rolService.js";

import usuarioFormulario from "./usuarioFormComponent.js";

import alertUI from "../../../components/ui/alert.js";

import { MESSAGES } from "../../../constants/messages.js";

const app = document.querySelector("#app");

const usuarioId = Number(app?.dataset.usuarioId);

const handleSubmit = async (request) => {
  usuarioFormulario.setLoading(true);

  try {
    await usuarioService.update(usuarioId, request);

    await alertUI.success(MESSAGES.SUCCESS.UPDATE);

    window.location.href = "/Usuario";
  } catch (error) {
    if (!usuarioFormulario.showServerErrors(error)) {
      await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
    }
  } finally {
    usuarioFormulario.setLoading(false);
  }
};

const loadData = async () => {
  if (!Number.isInteger(usuarioId) || usuarioId <= 0) {
    throw new Error("El identificador del usuario no es válido.");
  }

  const [usuario, roles] = await Promise.all([
    usuarioService.getById(usuarioId),
    rolService.getAll(),
  ]);

  usuarioFormulario.renderRoles(roles);

  usuarioFormulario.setData(usuario);
};

const init = async () => {
  try {
    usuarioFormulario.init(handleSubmit, {
      requirePassword: false,
    });

    await loadData();
  } catch (error) {
    await alertUI.error(
      error.userMessage ?? error.message ?? MESSAGES.ERROR.GENERIC,
    );
  }
};

export default {
  init,
};
