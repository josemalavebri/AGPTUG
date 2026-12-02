export function createAsignacionFormComponent() {
  const modalElement = document.querySelector("#assignmentModal");
  const form = document.querySelector("#assignmentForm");

  const proposalIdInput = document.querySelector("#proposalId");
  const reviewerSelect = document.querySelector("#reviewer");

  const selectedTitle = document.querySelector("#selectedTitle");
  const selectedStudents = document.querySelector("#selectedStudents");

  const saveButton = document.querySelector("#saveAssignmentButton");

  const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

  function setReviewers(revisores = []) {
    reviewerSelect.replaceChildren();

    reviewerSelect.add(new Option("Seleccionar docente", ""));

    revisores.forEach((revisor) => {
      const nombreCompleto = `${revisor.nombres} ${revisor.apellidos}`;

      reviewerSelect.add(new Option(nombreCompleto, revisor.id));
    });
  }

  function open(propuesta) {
    form.reset();
    form.classList.remove("was-validated");

    proposalIdInput.value = propuesta.id;

    selectedTitle.textContent = propuesta.titulo;

    const estudiantes = [propuesta.estudiante1, propuesta.estudiante2]
      .filter(Boolean)
      .map((estudiante) => `${estudiante.nombres} ${estudiante.apellidos}`);

    selectedStudents.textContent =
      estudiantes.join(" · ") || "Sin estudiantes registrados";

    modal.show();
  }

  function close() {
    modal.hide();
  }

  function validate() {
    const isValid = form.checkValidity();

    form.classList.add("was-validated");

    return isValid;
  }

  function getFormData() {
    return {
      propuestaId: Number(proposalIdInput.value),
      usuarioId: Number(reviewerSelect.value),
    };
  }

  function setSubmitting(isSubmitting) {
    saveButton.disabled = isSubmitting;

    saveButton.innerHTML = isSubmitting
      ? '<span class="spinner-border spinner-border-sm me-1"></span> Continuar...'
      : '<i class="bi bi-check-lg me-1"></i> Continuar';
  }

  return {
    setReviewers,
    open,
    close,
    validate,
    getFormData,
    setSubmitting,
  };
}
