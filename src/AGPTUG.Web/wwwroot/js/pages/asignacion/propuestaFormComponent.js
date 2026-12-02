export function createPropuestaFormComponent() {
  const modalElement = document.querySelector("#proposalModal");
  const form = document.querySelector("#proposalForm");

  const student1Select = document.querySelector("#proposalStudent1");
  const student2Select = document.querySelector("#proposalStudent2");

  const titleInput = document.querySelector("#proposalTitle");
  const generalObjectiveInput = document.querySelector(
    "#proposalGeneralObjective",
  );
  const specificObjectivesInput = document.querySelector(
    "#proposalSpecificObjectives",
  );
  const scopeInput = document.querySelector("#proposalScope");

  const saveButton = document.querySelector("#saveProposalButton");

  const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

  function setStudents(estudiantes = []) {
    student1Select.replaceChildren();
    student2Select.replaceChildren();

    student1Select.add(new Option("Seleccionar estudiante", ""));
    student2Select.add(new Option("Sin segundo estudiante", ""));

    estudiantes.forEach((estudiante) => {
      const nombreCompleto = `${estudiante.nombres} ${estudiante.apellidos}`;

      student1Select.add(new Option(nombreCompleto, estudiante.id));

      student2Select.add(new Option(nombreCompleto, estudiante.id));
    });
  }

  function updateSecondStudentOptions() {
    const student1Id = student1Select.value;

    Array.from(student2Select.options).forEach((option) => {
      if (!option.value) return;

      option.disabled = option.value === student1Id;
    });

    if (student2Select.value === student1Id) {
      student2Select.value = "";
    }
  }

  function open() {
    form.reset();
    form.classList.remove("was-validated");

    updateSecondStudentOptions();
    modal.show();
  }

  function close() {
    modal.hide();
  }

  function validate() {
    updateSecondStudentOptions();

    const isValid = form.checkValidity();

    form.classList.add("was-validated");

    return isValid;
  }

  function getFormData() {
    return {
      estudiante1Id: Number(student1Select.value),
      estudiante2Id: student2Select.value ? Number(student2Select.value) : null,
      titulo: titleInput.value.trim(),
      objetivoGeneral: generalObjectiveInput.value.trim(),
      objetivosEspecificos: specificObjectivesInput.value.trim(),
      alcance: scopeInput.value.trim(),
      documento: "",
    };
  }

  function setSubmitting(isSubmitting) {
    saveButton.disabled = isSubmitting;

    saveButton.innerHTML = isSubmitting
      ? '<span class="spinner-border spinner-border-sm me-1"></span> Registrando...'
      : '<i class="bi bi-check-lg me-1"></i> Registrar propuesta';
  }

  student1Select.addEventListener("change", updateSecondStudentOptions);

  return {
    setStudents,
    open,
    close,
    validate,
    getFormData,
    setSubmitting,
  };
}
