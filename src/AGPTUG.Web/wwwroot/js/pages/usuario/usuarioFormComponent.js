const form = document.querySelector("#usuarioForm");
const modalElement = document.querySelector("#usuarioModal");

const modalTitle = document.querySelector("#usuarioModalLabel");
const usuarioIdInput = document.querySelector("#usuarioId");
const nombreInput = document.querySelector("#nombreInput");
const correoInput = document.querySelector("#correoInput");
const contrasenaInput = document.querySelector("#contrasenaInput");
const passwordGroup = document.querySelector("#passwordGroup");
const rolesSelect = document.querySelector("#rolesSelect");
const saveButton = document.querySelector("#saveUsuarioButton");

let modal = null;

const initializeModal = () => {
  if (!modalElement) return;

  if (!window.bootstrap?.Modal) {
    throw new Error("Bootstrap Modal no está disponible.");
  }

  modal = window.bootstrap.Modal.getOrCreateInstance(modalElement);
};

const renderRoles = (roles = [], selectedIds = []) => {
  if (!rolesSelect) return;

  rolesSelect.replaceChildren();

  roles.forEach((role) => {
    const option = document.createElement("option");

    option.value = role.id;
    option.textContent = role.nombre;
    option.selected = selectedIds.includes(role.id);

    rolesSelect.appendChild(option);
  });
};

const getSelectedRoleIds = () =>
  Array.from(rolesSelect.selectedOptions).map((option) => Number(option.value));

const reset = () => {
  form?.reset();

  if (usuarioIdInput) usuarioIdInput.value = "";
  if (rolesSelect) rolesSelect.selectedIndex = -1;
};

const configureCreateMode = () => {
  modalTitle.textContent = "Nuevo usuario";

  passwordGroup?.classList.remove("d-none");
  contrasenaInput.required = true;
  contrasenaInput.disabled = false;
};

const configureEditMode = () => {
  modalTitle.textContent = "Editar usuario";

  passwordGroup?.classList.add("d-none");
  contrasenaInput.required = false;
  contrasenaInput.disabled = true;
};

const openCreate = (roles = []) => {
  reset();
  configureCreateMode();
  renderRoles(roles);

  modal?.show();
};

const openEdit = (usuario, roles = []) => {
  reset();
  configureEditMode();

  usuarioIdInput.value = usuario.id;
  nombreInput.value = usuario.nombre;
  correoInput.value = usuario.correo;

  const selectedIds = usuario.roles.map((role) => role.id);

  renderRoles(roles, selectedIds);

  modal?.show();
};

const close = () => {
  modal?.hide();
};

const setLoading = (loading) => {
  if (!saveButton) return;

  saveButton.disabled = loading;
  saveButton.textContent = loading ? "Guardando..." : "Guardar";
};

const getFormData = () => {
  const id = usuarioIdInput.value ? Number(usuarioIdInput.value) : null;

  const request = {
    nombre: nombreInput.value.trim(),
    correo: correoInput.value.trim(),
    idsRoles: getSelectedRoleIds(),
  };

  if (id === null) {
    request.contrasena = contrasenaInput.value;
  }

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
