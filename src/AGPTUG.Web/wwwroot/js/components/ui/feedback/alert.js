const swalClasses = {
  popup: "agptug-swal__popup p-4",
  title: "agptug-swal__title",
  htmlContainer: "agptug-swal__message",
  confirmButton: "agptug-swal__confirm px-4 py-2",
  cancelButton: "agptug-swal__cancel px-4 py-2",
  icon: "agptug-swal__icon",
  timerProgressBar: "agptug-swal__progress",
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
      popup: "agptug-swal__toast p-3",
      title: "agptug-swal__title",
      htmlContainer: "agptug-swal__message",
      icon: "agptug-swal__icon",
      timerProgressBar: "agptug-swal__progress",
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
