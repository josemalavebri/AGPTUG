import authStorage from "../../../auth/authStorage.js";

let showing = false;

const show = async (dependencies = {}) => {
  if (showing) {
    console.log("[AGPTUG sesión] El modal ya está abierto");
    return;
  }
  showing = true;

  const browser = dependencies.browser ?? globalThis.window;
  const swal = dependencies.swal ?? globalThis.Swal;
  const storage = dependencies.storage ?? authStorage;
  console.log("[AGPTUG sesión] Abriendo aviso de expiración", { sweetAlertDisponible: Boolean(swal?.fire) });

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
          popup: "agptug-swal__popup p-4",
          title: "agptug-swal__title",
          htmlContainer: "agptug-swal__message",
          confirmButton: "agptug-swal__confirm px-4 py-2",
          icon: "agptug-swal__icon",
        },
        buttonsStyling: false,
      });
      console.log("[AGPTUG sesión] Aviso cerrado por el usuario");
    } else {
      console.log("[AGPTUG sesión] Usando alerta nativa");
      browser.alert("El tiempo de sesión expiró. Debe volver a iniciar sesión para continuar.");
    }
  } catch {
    console.log("[AGPTUG sesión] Falló el aviso; intentando alerta nativa");
    try {
      browser?.alert?.("El tiempo de sesión expiró. Debe volver a iniciar sesión para continuar.");
    } catch {
      // El acceso debe continuar aunque la alerta nativa esté bloqueada.
    }
  }

  console.log("[AGPTUG sesión] Redirigiendo a /Auth/Index");
  browser.location.href = "/Auth/Index";
};

export default { show };
