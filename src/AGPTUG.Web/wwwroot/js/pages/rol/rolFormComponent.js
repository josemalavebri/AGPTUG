const form = document.querySelector("#rolForm");
const modalElement = document.querySelector("#rolModal");
const modalTitle = document.querySelector("#rolModalLabel");
const rolIdInput = document.querySelector("#rolId");
const nombreInput = document.querySelector("#nombreInput");
const saveButton = document.querySelector("#saveRolButton");

let modal = null;

const initializeModal = () => {
  if (!modalElement) return;

  if (!window.bootstrap?.Modal) {
    throw new Error("Bootstrap Modal no está disponible.");
  }

  modal = window.bootstrap.Modal.getOrCreateInstance(modalElement);
};

const reset = () => {
  form?.reset();

  if (rolIdInput) {
    rolIdInput.value = "";
  }
};

const openCreate = () => {
  reset();

  modalTitle.textContent = "Nuevo rol";
  modal?.show();
};

const openEdit = (rol) => {
  reset();

  modalTitle.textContent = "Editar rol";
  rolIdInput.value = rol.id;
  nombreInput.value = rol.nombre;

  modal?.show();
};

const close = () => modal?.hide();

const setLoading = (loading) => {
  if (!saveButton) return;

  saveButton.disabled = loading;
  saveButton.textContent = loading ? "Guardando..." : "Guardar";
};

const getFormData = () => {
  const id = rolIdInput.value ? Number(rolIdInput.value) : null;

  const request = {
    nombre: nombreInput.value.trim(),
  };

  return { id, request };
};

const init = (onSubmit) => {
  if (!form) return;

  initializeModal();

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (!form.reportValidity()) return;

    const { id, request } = getFormData();

    await onSubmit?.({ id, request });
  });
};

export default {
  init,
  openCreate,
  openEdit,
  close,
  setLoading,
};
