import authService from "../../../services/authService.js";
import alertUI from "../../../components/ui/alert.js";

const init = async () => {
  const form = document.getElementById("loginForm");
  if (!form) return;

  const errorAlert = document.getElementById("loginErrorAlert");

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (errorAlert) errorAlert.classList.add("d-none");

    const correo = document.getElementById("correo").value;
    const password = document.getElementById("password").value;

    try {
      await authService.login({ correo, password });
      window.location.href = "/Propuestas/Explorador";
    } catch (error) {
      const mensaje = error?.userMessage || "Correo o contraseña incorrectos.";

      if (errorAlert) {
        errorAlert.textContent = mensaje;
        errorAlert.classList.remove("d-none");
      } else {
        alertUI.toast(mensaje, "warning");
      }
    }
  });
};

export default {
  init,
};
