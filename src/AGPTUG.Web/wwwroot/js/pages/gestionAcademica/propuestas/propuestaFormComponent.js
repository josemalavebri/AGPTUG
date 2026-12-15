export function createPropuestaFormComponent() {
  const form = document.querySelector("#propuestaForm");

  if (!form) {
    return null;
  }

  const estudiante1 = form.querySelector("#estudiante1");
  const estudiante2 = form.querySelector("#estudiante2");

  const sublineaInvestigacion = form.querySelector("#sublineaInvestigacion");

  const tieneDocenteAuspiciante = form.querySelector(
    "#tieneDocenteAuspiciante",
  );

  const docenteAuspicia = form.querySelector("#docenteAuspicia");
  const docenteAuspicianteGroup = form.querySelector(
    "#docenteAuspicianteGroup",
  );

  const esProyectoFci = form.querySelector("#esProyectoFci");
  const nombreFci = form.querySelector("#nombreFci");
  const nombreFciGroup = form.querySelector("#nombreFciGroup");

  const esPiloto = form.querySelector("#esPiloto");
  const pilotoAnterior = form.querySelector("#pilotoAnterior");
  const pilotoAnteriorGroup = form.querySelector("#pilotoAnteriorGroup");

  const saveButton = form.querySelector("#savePropuestaButton");

  const getSelectValue = (select) => {
    return select?.value ? Number(select.value) : null;
  };

  const populateSelect = (select, items, placeholder) => {
    if (!select) return;

    select.innerHTML = `<option value="">${placeholder}</option>`;

    items.forEach((item) => {
      const option = document.createElement("option");

      option.value = item.id;
      option.textContent = item.nombre;

      select.appendChild(option);
    });
  };

  const setStudents = (estudiantes) => {
    const availableStudents = estudiantes.map((estudiante) => ({
      id: estudiante.id,
      nombre: `${estudiante.nombres} ${estudiante.apellidos} - ${estudiante.cedula}`,
    }));

    populateSelect(estudiante1, availableStudents, "Seleccione un estudiante");

    populateSelect(
      estudiante2,
      availableStudents,
      "Seleccione un estudiante (opcional)",
    );

    updateStudentOptions();
  };

  const setSublineas = (sublineas) => {
    const availableSublineas = sublineas.filter((sublinea) => sublinea.activo);

    populateSelect(
      sublineaInvestigacion,
      availableSublineas,
      "Seleccione una sublínea",
    );
  };

  const setPilotos = (pilotos) => {
    const availablePilotos = pilotos.filter((piloto) => piloto.activo);

    populateSelect(
      pilotoAnterior,
      availablePilotos,
      "Seleccione un piloto anterior",
    );
  };

  const updateStudentOptions = () => {
    if (!estudiante1 || !estudiante2) return;

    const selectedStudentId = estudiante1.value;

    Array.from(estudiante2.options).forEach((option) => {
      if (!option.value) return;

      option.disabled = option.value === selectedStudentId;
    });

    if (estudiante2.value === selectedStudentId) {
      estudiante2.value = "";
    }
  };

  const updateConditionalFields = () => {
    const hasSponsor = tieneDocenteAuspiciante.checked;
    const isFciProject = esProyectoFci.checked;
    const isPilot = esPiloto.checked;

    docenteAuspicianteGroup.classList.toggle("d-none", !hasSponsor);
    docenteAuspicia.required = hasSponsor;

    if (!hasSponsor) {
      docenteAuspicia.value = "";
    }

    nombreFciGroup.classList.toggle("d-none", !isFciProject);
    nombreFci.required = isFciProject;

    if (!isFciProject) {
      nombreFci.value = "";
    }

    pilotoAnteriorGroup.classList.toggle("d-none", isPilot);

    // El piloto anterior siempre es opcional.
    pilotoAnterior.required = false;

    if (isPilot) {
      pilotoAnterior.value = "";
    }
  };

  const validate = () => {
    form.classList.add("was-validated");

    updateConditionalFields();

    const student1Id = estudiante1.value;
    const student2Id = estudiante2.value;

    const validStudents =
      student1Id && (!student2Id || student1Id !== student2Id);

    return form.checkValidity() && validStudents;
  };

  const getFormData = () => {
    const estudiantesIds = [
      getSelectValue(estudiante1),
      getSelectValue(estudiante2),
    ].filter(Boolean);

    return {
      estudiantesIds,

      esPiloto: esPiloto.checked,

      pilotoId: !esPiloto.checked ? getSelectValue(pilotoAnterior) : null,

      sublineaInvestigacionId: getSelectValue(sublineaInvestigacion),

      tieneDocenteAuspiciante: tieneDocenteAuspiciante.checked,

      docenteAuspicia: tieneDocenteAuspiciante.checked
        ? docenteAuspicia.value.trim()
        : "",

      esProyectoFci: esProyectoFci.checked,

      nombreFci: esProyectoFci.checked ? nombreFci.value.trim() : null,

      titulo: form.querySelector("#propuestaTitulo").value.trim(),

      objetivoGeneral: form.querySelector("#objetivoGeneral").value.trim(),

      objetivosEspecificos: form
        .querySelector("#objetivosEspecificos")
        .value.trim(),

      alcance: form.querySelector("#alcance").value.trim(),

      documento: null,
    };
  };

  const setSubmitting = (isSubmitting) => {
    if (!saveButton) return;

    saveButton.disabled = isSubmitting;

    saveButton.innerHTML = isSubmitting
      ? `<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Guardando...`
      : `<i class="bi bi-check-lg me-1"></i>Guardar propuesta`;
  };

  const reset = () => {
    form.reset();

    form.classList.remove("was-validated");

    setSubmitting(false);

    updateConditionalFields();
    updateStudentOptions();
  };

  const initEvents = () => {
    estudiante1.addEventListener("change", updateStudentOptions);

    tieneDocenteAuspiciante.addEventListener("change", updateConditionalFields);

    esProyectoFci.addEventListener("change", updateConditionalFields);

    esPiloto.addEventListener("change", updateConditionalFields);

    form.addEventListener("reset", () => {
      requestAnimationFrame(() => {
        updateConditionalFields();
        updateStudentOptions();
        form.classList.remove("was-validated");
      });
    });
  };

  initEvents();
  updateConditionalFields();

  return {
    form,
    reset,
    validate,
    getFormData,
    setStudents,
    setSublineas,
    setPilotos,
    setSubmitting,
  };
}
