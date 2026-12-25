import showValidationErrors from "../../../components/ui/validationErrors.js";

export function createEstudianteFormComponent() {
  const modalElement = document.querySelector("#estudianteModal");
  const form = document.querySelector("#estudianteForm");
  const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

  const fields = {
    id: document.querySelector("#estudianteId"),
    cedula: document.querySelector("#estudianteCedula"),
    nombres: document.querySelector("#estudianteNombres"),
    apellidos: document.querySelector("#estudianteApellidos"),
    carrera: document.querySelector("#estudianteCarrera"),
    correo: document.querySelector("#estudianteCorreo"),
    telefono: document.querySelector("#estudianteTelefono"),
  };

  const title = document.querySelector("#estudianteModalTitle");
  const saveButton = document.querySelector("#saveEstudianteButton");

  function reset() {
    form.reset();
    form.classList.remove("was-validated");

    fields.id.value = "";

    setSubmitting(false);
  }

  function setCarreras(carreras) {
    fields.carrera.innerHTML = `
      <option value="">Selecciona una carrera</option>
    `;

    carreras.forEach((carrera) => {
      const option = document.createElement("option");

      option.value = carrera.id;
      option.textContent = carrera.nombre;

      fields.carrera.appendChild(option);
    });
  }

  function openCreate() {
    reset();

    title.textContent = "Nuevo estudiante";
    saveButton.textContent = "Guardar estudiante";

    modal.show();
  }

  function openEdit(estudiante) {
    reset();

    title.textContent = "Editar estudiante";
    saveButton.textContent = "Guardar cambios";

    fields.id.value = estudiante.id;
    fields.cedula.value = estudiante.cedula;
    fields.nombres.value = estudiante.nombres;
    fields.apellidos.value = estudiante.apellidos;
    fields.carrera.value = estudiante.carreraId;
    fields.correo.value = estudiante.correo;
    fields.telefono.value = estudiante.telefono ?? "";

    modal.show();
  }

  function getFormData() {
    return {
      cedula: fields.cedula.value.trim(),
      nombres: fields.nombres.value.trim(),
      apellidos: fields.apellidos.value.trim(),
      carreraId: Number(fields.carrera.value),
      correo: fields.correo.value.trim(),
      telefono: fields.telefono.value.trim(),
    };
  }

  function getId() {
    return Number(fields.id.value) || null;
  }

  function validate() {
    form.classList.add("was-validated");

    const isValid = form.checkValidity();
    [fields.cedula, fields.correo, fields.telefono].forEach((field) => {
      field.setCustomValidity("");
    });

    return isValid;
  }

  function showServerErrors(error) {
    return showValidationErrors(form, error, {
      cedula: fields.cedula,
      nombres: fields.nombres,
      apellidos: fields.apellidos,
      correo: fields.correo,
      telefono: fields.telefono,
      carreraId: fields.carrera,
    });
  }

  function setSubmitting(isSubmitting) {
    saveButton.disabled = isSubmitting;

    saveButton.innerHTML = isSubmitting
      ? '<span class="spinner-border spinner-border-sm me-2"></span>Guardando...'
      : getId()
        ? "Guardar cambios"
        : "Guardar estudiante";
  }

  function close() {
    modal.hide();
  }

  form.addEventListener("hidden.bs.modal", reset);

  return {
    form,
    openCreate,
    openEdit,
    getFormData,
    getId,
    validate,
    showServerErrors,
    setSubmitting,
    setCarreras,
    close,
  };
}
