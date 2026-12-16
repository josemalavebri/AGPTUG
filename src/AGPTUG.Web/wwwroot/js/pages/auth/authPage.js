import authService from "../../services/auth/authService.js";
import alertUI from "../../components/ui/alert.js";

const init = async () => {
  const form = document.getElementById("loginForm");
  if (!form) return;

  const errorAlert = document.getElementById("loginErrorAlert");

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (errorAlert) {
      errorAlert.classList.add("d-none");
    }

    const correo = document.getElementById("correo").value;
    const password = document.getElementById("password").value;

    try {
      await authService.login({ correo, password });

      const app = document.getElementById("app");
      window.location.href = app.dataset.redirectUrl;
    } catch (error) {
      const mensaje = "Credenciales incorrectas o no autorizado.";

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
