const swalClasses = {
  popup: "agptug-swal-popup",
  title: "agptug-swal-title",
  htmlContainer: "agptug-swal-message",
  confirmButton: "agptug-swal-confirm",
  cancelButton: "agptug-swal-cancel",
  icon: "agptug-swal-icon",
  timerProgressBar: "agptug-swal-progress",
};

const showSuccess = (message, title = "Éxito") => {
  return Swal.fire({
    title,
    text: message,
    icon: "success",
    confirmButtonText: "Aceptar",
    customClass: swalClasses,
    buttonsStyling: false,
  });
};

const showError = (message, title = "Error") => {
  return Swal.fire({
    title,
    text: message,
    icon: "error",
    confirmButtonText: "Aceptar",
    customClass: swalClasses,
    buttonsStyling: false,
  });
};

const showToast = (message, icon = "success") => {
  return Swal.fire({
    text: message,
    icon,
    toast: true,
    position: "top-end",
    showConfirmButton: false,
    timer: 2500,
    timerProgressBar: true,
    customClass: {
      popup: "agptug-swal-toast",
      title: "agptug-swal-title",
      htmlContainer: "agptug-swal-message",
      icon: "agptug-swal-icon",
      timerProgressBar: "agptug-swal-progress",
    },
  });
};

const showConfirm = ({
  message,
  title = "Confirmación",
  confirmText = "Sí",
  cancelText = "Cancelar",
} = {}) => {
  return Swal.fire({
    title,
    text: message,
    icon: "warning",
    showCancelButton: true,
    confirmButtonText: confirmText,
    cancelButtonText: cancelText,
    customClass: swalClasses,
    buttonsStyling: false,
    reverseButtons: true,
  }).then((result) => result.isConfirmed);
};

export default {
  success: showSuccess,
  error: showError,
  confirm: showConfirm,
  toast: showToast,
};
