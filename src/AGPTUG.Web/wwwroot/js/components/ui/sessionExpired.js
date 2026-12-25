import authStorage from "../../auth/authStorage.js";

let showing = false;

const show = async (dependencies = {}) => {
  if (showing) return;
  showing = true;

  const browser = dependencies.browser ?? globalThis.window;
  const swal = dependencies.swal ?? globalThis.Swal;
  const storage = dependencies.storage ?? authStorage;

  try {
    storage.removeUser();

    if (swal?.fire) {
      await swal.fire({
        title: "La sesión expiró",
        text: "El tiempo de sesión expiró. Debe volver a iniciar sesión para continuar.",
        icon: "warning",
        confirmButtonText: "Iniciar sesión",
        allowOutsideClick: false,
        allowEscapeKey: false,
        showCancelButton: false,
        customClass: {
          popup: "agptug-swal-popup",
          title: "agptug-swal-title",
          htmlContainer: "agptug-swal-message",
          confirmButton: "agptug-swal-confirm",
          icon: "agptug-swal-icon",
        },
        buttonsStyling: false,
      });
    } else {
      browser.alert("El tiempo de sesión expiró. Debe volver a iniciar sesión para continuar.");
    }
  } catch {
    browser?.alert?.("El tiempo de sesión expiró. Debe volver a iniciar sesión para continuar.");
  }

  browser.location.href = "/Auth/Index";
};

export default { show };
