export function createPropuestaFormComponent() {
  const form = document.querySelector("#propuestaForm");

  const estudiante1Select = document.querySelector("#estudiante1");
  const estudiante2Select = document.querySelector("#estudiante2");

  const pilotoCheckbox = document.querySelector("#piloto");

  const saveButton = document.querySelector("#savePropuestaButton");

  function setStudents(estudiantes = []) {
    estudiante1Select.replaceChildren(new Option("Seleccionar estudiante", ""));

    estudiante2Select.replaceChildren(new Option("Sin segundo estudiante", ""));

    estudiantes.forEach((estudiante) => {
      const nombreCompleto = `${estudiante.nombres} ${estudiante.apellidos}`;

      const texto = `${estudiante.cedula} - ${nombreCompleto}`;

      estudiante1Select.add(new Option(texto, estudiante.id));
      estudiante2Select.add(new Option(texto, estudiante.id));
    });

    updateStudentOptions();
  }

  function updateStudentOptions(changedSelect = null) {
    const estudiante1Id = estudiante1Select.value;
    const estudiante2Id = estudiante2Select.value;

    if (estudiante1Id && estudiante1Id === estudiante2Id) {
      if (changedSelect === estudiante1Select) {
        estudiante2Select.value = "";
      } else {
        estudiante1Select.value = "";
      }
    }

    const selected1 = estudiante1Select.value;
    const selected2 = estudiante2Select.value;

    Array.from(estudiante1Select.options).forEach((option) => {
      option.disabled = option.value !== "" && option.value === selected2;
    });

    Array.from(estudiante2Select.options).forEach((option) => {
      option.disabled = option.value !== "" && option.value === selected1;
    });
  }

  function getFormData() {
    return {
      estudiante1Id: Number(estudiante1Select.value),

      estudiante2Id: estudiante2Select.value
        ? Number(estudiante2Select.value)
        : null,

      titulo: form.elements["Titulo"].value.trim(),

      objetivoGeneral: form.elements["ObjetivoGeneral"].value.trim(),

      objetivosEspecificos: form.elements["ObjetivosEspecificos"].value.trim(),

      alcance: form.elements["Alcance"].value.trim(),

      documento: "",

      piloto: pilotoCheckbox.checked,
    };
  }

  function validate() {
    form.classList.add("was-validated");

    if (!form.checkValidity()) {
      form.reportValidity();
      return false;
    }

    if (
      estudiante1Select.value &&
      estudiante1Select.value === estudiante2Select.value
    ) {
      estudiante2Select.setCustomValidity(
        "Los estudiantes deben ser diferentes.",
      );

      estudiante2Select.reportValidity();
      estudiante2Select.setCustomValidity("");

      return false;
    }

    return true;
  }

  function reset() {
    form.reset();

    form.classList.remove("was-validated");

    updateStudentOptions();
  }

  function setSubmitting(isSubmitting) {
    saveButton.disabled = isSubmitting;

    saveButton.innerHTML = isSubmitting
      ? '<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Registrando...'
      : '<i class="bi bi-check-lg me-1"></i>Registrar propuesta';
  }

  estudiante1Select.addEventListener("change", () => {
    updateStudentOptions(estudiante1Select);
  });

  estudiante2Select.addEventListener("change", () => {
    updateStudentOptions(estudiante2Select);
  });

  return {
    form,
    setStudents,
    getFormData,
    validate,
    reset,
    setSubmitting,
  };
}
