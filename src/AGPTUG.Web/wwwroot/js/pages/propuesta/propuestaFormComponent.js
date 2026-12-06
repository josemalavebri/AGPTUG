export function createPropuestaFormComponent() {
  const form = document.querySelector("#propuestaForm");

  if (!form) return null;

  const fields = {
    estudiante1: document.querySelector("#estudiante1"),
    estudiante2: document.querySelector("#estudiante2"),

    sublineaInvestigacion: document.querySelector("#sublineaInvestigacion"),

    titulo: document.querySelector("#propuestaTitulo"),
    objetivoGeneral: document.querySelector("#objetivoGeneral"),
    objetivosEspecificos: document.querySelector("#objetivosEspecificos"),
    alcance: document.querySelector("#alcance"),

    tieneDocenteAuspiciante: document.querySelector("#tieneDocenteAuspiciante"),
    docenteAuspicia: document.querySelector("#docenteAuspicia"),

    esProyectoFci: document.querySelector("#esProyectoFci"),
    nombreFci: document.querySelector("#nombreFci"),

    esPiloto: document.querySelector("#esPiloto"),
    pilotoAnterior: document.querySelector("#pilotoAnterior"),
  };

  const groups = {
    docenteAuspiciante: document.querySelector("#docenteAuspicianteGroup"),
    nombreFci: document.querySelector("#nombreFciGroup"),
    pilotoAnterior: document.querySelector("#pilotoAnteriorGroup"),
  };

  const saveButton = document.querySelector("#savePropuestaButton");

  // FORMULARIO

  function reset() {
    form.reset();
    form.classList.remove("was-validated");

    setSubmitting(false);
    updateConditionalFields();
    updateStudentOptions();
  }

  function validate() {
    form.classList.add("was-validated");

    const estudiantesValidos =
      fields.estudiante1.value !== "" &&
      (fields.estudiante2.value === "" ||
        fields.estudiante1.value !== fields.estudiante2.value);

    const docenteValido =
      !fields.tieneDocenteAuspiciante.checked ||
      fields.docenteAuspicia.value.trim() !== "";

    const fciValido =
      !fields.esProyectoFci.checked || fields.nombreFci.value.trim() !== "";

    return (
      form.checkValidity() && estudiantesValidos && docenteValido && fciValido
    );
  }

  function getFormData() {
    const estudiantesIds = [
      Number(fields.estudiante1.value),
      fields.estudiante2.value ? Number(fields.estudiante2.value) : null,
    ].filter((id) => id !== null);

    return {
      estudiantesIds,

      esPiloto: fields.esPiloto.checked,

      pilotoId:
        !fields.esPiloto.checked && fields.pilotoAnterior.value
          ? Number(fields.pilotoAnterior.value)
          : null,

      sublineaInvestigacionId: Number(fields.sublineaInvestigacion.value),

      tieneDocenteAuspiciante: fields.tieneDocenteAuspiciante.checked,

      docenteAuspicia: fields.tieneDocenteAuspiciante.checked
        ? fields.docenteAuspicia.value.trim()
        : "",

      esProyectoFci: fields.esProyectoFci.checked,

      nombreFci: fields.esProyectoFci.checked
        ? fields.nombreFci.value.trim()
        : null,

      titulo: fields.titulo.value.trim(),
      objetivoGeneral: fields.objetivoGeneral.value.trim(),
      objetivosEspecificos: fields.objetivosEspecificos.value.trim(),
      alcance: fields.alcance.value.trim(),

      documento: null,
    };
  }

  // CARGA DE OPCIONES

  function populateSelect(select, items, placeholder, getLabel) {
    select.replaceChildren();

    const defaultOption = document.createElement("option");
    defaultOption.value = "";
    defaultOption.textContent = placeholder;

    select.appendChild(defaultOption);

    items.forEach((item) => {
      const option = document.createElement("option");

      option.value = item.id;
      option.textContent = getLabel(item);

      select.appendChild(option);
    });
  }

  function setStudents(estudiantes = []) {
    populateSelect(
      fields.estudiante1,
      estudiantes,
      "Seleccione un estudiante",
      (estudiante) =>
        `${estudiante.cedula} - ${estudiante.nombres} ${estudiante.apellidos}`,
    );

    populateSelect(
      fields.estudiante2,
      estudiantes,
      "Sin segundo estudiante",
      (estudiante) =>
        `${estudiante.cedula} - ${estudiante.nombres} ${estudiante.apellidos}`,
    );

    updateStudentOptions();
  }

  function setSublineas(sublineas = []) {
    const sublineasActivas = sublineas.filter((sublinea) => sublinea.activo);

    populateSelect(
      fields.sublineaInvestigacion,
      sublineasActivas,
      "Seleccione una sublínea",
      (sublinea) => sublinea.nombre,
    );
  }

  function setPilotos(pilotos = []) {
    populateSelect(
      fields.pilotoAnterior,
      pilotos.filter((piloto) => piloto.activo),
      "No continúa un piloto anterior",
      (piloto) => piloto.nombre,
    );
  }

  // PARTICIPANTES

  function updateStudentOptions() {
    const estudiante1Id = fields.estudiante1.value;

    Array.from(fields.estudiante2.options).forEach((option) => {
      if (!option.value) return;

      option.disabled = option.value === estudiante1Id;
    });

    if (
      fields.estudiante2.value &&
      fields.estudiante2.value === estudiante1Id
    ) {
      fields.estudiante2.value = "";
    }
  }

  // CAMPOS CONDICIONALES

  function updateConditionalFields() {
    groups.docenteAuspiciante.classList.toggle(
      "d-none",
      !fields.tieneDocenteAuspiciante.checked,
    );

    groups.nombreFci.classList.toggle("d-none", !fields.esProyectoFci.checked);

    groups.pilotoAnterior.classList.toggle("d-none", fields.esPiloto.checked);

    fields.docenteAuspicia.required = fields.tieneDocenteAuspiciante.checked;

    fields.nombreFci.required = fields.esProyectoFci.checked;

    if (!fields.tieneDocenteAuspiciante.checked) {
      fields.docenteAuspicia.value = "";
    }

    if (!fields.esProyectoFci.checked) {
      fields.nombreFci.value = "";
    }

    if (fields.esPiloto.checked) {
      fields.pilotoAnterior.value = "";
    }
  }

  // ENVÍO

  function setSubmitting(submitting) {
    saveButton.disabled = submitting;

    saveButton.textContent = submitting ? "Guardando..." : "Guardar propuesta";
  }

  function close() {
    reset();
  }

  // EVENTOS

  fields.estudiante1.addEventListener("change", updateStudentOptions);

  fields.estudiante2.addEventListener("change", updateStudentOptions);

  fields.tieneDocenteAuspiciante.addEventListener(
    "change",
    updateConditionalFields,
  );

  fields.esProyectoFci.addEventListener("change", updateConditionalFields);

  fields.esPiloto.addEventListener("change", updateConditionalFields);

  form.addEventListener("reset", () => {
    requestAnimationFrame(() => {
      updateConditionalFields();
      updateStudentOptions();
    });
  });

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
    close,
  };
}
