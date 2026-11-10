import authService from "../services/authService.js";
import authStorage from "./authStorage.js";
import alertUI from "../components/ui/alert.js";

const init = () => {
  const logoutButton = document.getElementById("logoutButton");

  if (!logoutButton) {
    return;
  }

  logoutButton.addEventListener("click", async (event) => {
    event.preventDefault();

    const confirmed = await alertUI.confirm({
      title: "Cerrar sesión",
      message: "¿Desea cerrar sesión?",
      confirmText: "Sí, cerrar sesión",
      cancelText: "Cancelar",
    });

    if (!confirmed) {
      return;
    }

    try {
      await authService.logout();
    } catch (error) {
      console.warn("No se pudo notificar el logout al servidor:", error);
    } finally {
      authStorage.removeSession();
      window.location.href = "/Account/Login";
    }
  });
};

export default {
  init,
};
