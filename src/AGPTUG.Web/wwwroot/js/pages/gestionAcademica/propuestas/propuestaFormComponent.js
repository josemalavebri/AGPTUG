import { createEstudianteSelectorModalComponent } from "./estudianteSelectorModal.js";
import { createPilotoSelectorModalComponent } from "./pilotoSelectorModal.js";
import showValidationErrors from "../../../components/ui/validationErrors.js";

export function createPropuestaFormComponent() {
  const form = document.querySelector("#propuestaForm");

  if (!form) {
    console.error("No se encontró #propuestaForm.");
    return null;
  }

  const estudiante1 = form.querySelector("#estudiante1");
  const estudiante2 = form.querySelector("#estudiante2");

  const sublineaInvestigacion = form.querySelector("#sublineaInvestigacion");

  const propuestaTitulo = form.querySelector("#propuestaTitulo");
  const objetivoGeneral = form.querySelector("#objetivoGeneral");
  const objetivosEspecificos = form.querySelector("#objetivosEspecificos");
  const alcance = form.querySelector("#alcance");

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

  const saveButton = form.querySelector("#guardarPropuestaButton");

  // --------------------------------------------------
  // SELECTOR DE ESTUDIANTES
  // --------------------------------------------------

  const estudianteSelector = createEstudianteSelectorModalComponent({
    onSelect: handleStudentSelection,
  });

  function handleStudentSelection({ select, estudiante }) {
    const otherSelect = select === estudiante1 ? estudiante2 : estudiante1;

    // Evitar estudiantes duplicados.
    if (otherSelect.value && Number(otherSelect.value) === estudiante.id) {
      return;
    }

    const nombre =
      `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim();

    const option = document.createElement("option");

    option.value = estudiante.id;
    option.textContent = `${nombre} - ${estudiante.cedula ?? ""}`;

    // Mantener el placeholder y reemplazar
    // cualquier selección anterior.
    select.replaceChildren(select.options[0], option);

    select.value = String(estudiante.id);

    select.dispatchEvent(new Event("change", { bubbles: true }));

    updateStudentOptions();
  }

  // --------------------------------------------------
  // SELECTOR DE PILOTOS
  // --------------------------------------------------

  const pilotoSelector = createPilotoSelectorModalComponent({
    onSelect: handlePilotoSelection,
  });

  function handlePilotoSelection(piloto) {
    if (!pilotoAnterior) return;

    const option = document.createElement("option");

    option.value = piloto.id;
    option.textContent = piloto.titulo;

    // Mantener el placeholder y reemplazar
    // cualquier selección anterior.
    pilotoAnterior.replaceChildren(pilotoAnterior.options[0], option);

    pilotoAnterior.value = String(piloto.id);

    pilotoAnterior.dispatchEvent(new Event("change", { bubbles: true }));
  }

  // --------------------------------------------------
  // UTILIDADES
  // --------------------------------------------------

  const getSelectValue = (select) => {
    return select?.value ? Number(select.value) : null;
  };

  function populateSelect(select, items, placeholder) {
    if (!select) return;

    select.replaceChildren();

    const defaultOption = document.createElement("option");

    defaultOption.value = "";
    defaultOption.textContent = placeholder;

    select.appendChild(defaultOption);

    items.forEach((item) => {
      const option = document.createElement("option");

      option.value = item.id;
      option.textContent = item.nombre;

      select.appendChild(option);
    });
  }

  // --------------------------------------------------
  // SUBLÍNEAS
  // --------------------------------------------------

  function setSublineas(sublineas = []) {
    populateSelect(
      sublineaInvestigacion,
      sublineas,
      "Seleccione una sublínea",
    );
  }

  // --------------------------------------------------
  // PARTICIPANTES
  // --------------------------------------------------

  function updateStudentOptions() {
    if (!estudiante1 || !estudiante2) return;

    const selectedStudentId = estudiante1.value;

    Array.from(estudiante2.options).forEach((option) => {
      if (!option.value) return;

      option.disabled = option.value === selectedStudentId;
    });

    if (estudiante2.value === selectedStudentId) {
      estudiante2.value = "";
    }
  }

  // --------------------------------------------------
  // CAMPOS CONDICIONALES
  // --------------------------------------------------

  function updateConditionalFields() {
    const hasSponsor = tieneDocenteAuspiciante.checked;
    const isFciProject = esProyectoFci.checked;

    docenteAuspicianteGroup?.classList.toggle("d-none", !hasSponsor);

    docenteAuspicia.required = hasSponsor;

    if (!hasSponsor) {
      docenteAuspicia.value = "";
    }

    nombreFciGroup?.classList.toggle("d-none", !isFciProject);

    nombreFci.required = isFciProject;

    if (!isFciProject) {
      nombreFci.value = "";
    }

    // EsPiloto y PilotoId son independientes.
  }

  // --------------------------------------------------
  // VALIDACIÓN
  // --------------------------------------------------

  function validate() {
    form.classList.add("was-validated");

    updateConditionalFields();

    const student1Id = estudiante1.value;
    const student2Id = estudiante2.value;

    const validStudents =
      Boolean(student1Id) && (!student2Id || student1Id !== student2Id);

    return form.checkValidity() && validStudents;
  }

  function showServerErrors(error) {
    return showValidationErrors(form, error, {
      estudiantesIds: estudiante1,
      pilotoId: pilotoAnterior,
      sublineaInvestigacionId: sublineaInvestigacion,
      docenteAuspicia,
      nombreFci,
      titulo: propuestaTitulo,
      objetivoGeneral,
      objetivosEspecificos,
      alcance,
    });
  }

  // --------------------------------------------------
  // OBTENER DATOS
  // --------------------------------------------------

  function getFormData() {
    const estudiantesIds = [
      getSelectValue(estudiante1),
      getSelectValue(estudiante2),
    ].filter((id) => id !== null);

    return {
      estudiantesIds,

      esPiloto: esPiloto.checked,

      pilotoId: getSelectValue(pilotoAnterior),

      sublineaInvestigacionId: getSelectValue(sublineaInvestigacion),

      tieneDocenteAuspiciante: tieneDocenteAuspiciante.checked,

      docenteAuspicia: tieneDocenteAuspiciante.checked
        ? docenteAuspicia.value.trim()
        : "",

      esProyectoFci: esProyectoFci.checked,

      nombreFci: esProyectoFci.checked ? nombreFci.value.trim() : null,

      titulo: propuestaTitulo.value.trim(),

      objetivoGeneral: objetivoGeneral.value.trim(),

      objetivosEspecificos: objetivosEspecificos.value.trim(),

      alcance: alcance.value.trim(),

      documento: null,
    };
  }

  // --------------------------------------------------
  // ESTADO DEL BOTÓN
  // --------------------------------------------------

  function setSubmitting(isSubmitting) {
    if (!saveButton) return;

    saveButton.disabled = isSubmitting;

    saveButton.innerHTML = isSubmitting
      ? `<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Guardando...`
      : `<i class="bi bi-check-lg me-1"></i>Crear propuesta`;
  }

  // --------------------------------------------------
  // REINICIAR FORMULARIO
  // --------------------------------------------------

  function reset() {
    form.reset();

    form.classList.remove("was-validated");

    setSubmitting(false);

    estudianteSelector?.reset();
    pilotoSelector?.reset();

    updateConditionalFields();
    updateStudentOptions();
  }

  // --------------------------------------------------
  // EVENTOS
  // --------------------------------------------------

  function initEvents() {
    estudiante1?.addEventListener("change", updateStudentOptions);

    tieneDocenteAuspiciante?.addEventListener(
      "change",
      updateConditionalFields,
    );

    esProyectoFci?.addEventListener("change", updateConditionalFields);

    form.addEventListener("reset", () => {
      requestAnimationFrame(() => {
        estudianteSelector?.reset();
        pilotoSelector?.reset();

        updateConditionalFields();
        updateStudentOptions();

        form.classList.remove("was-validated");
      });
    });
  }

  initEvents();

  updateConditionalFields();

  return {
    form,
    reset,
    validate,
    showServerErrors,
    getFormData,
    setSublineas,
    setSubmitting,
  };
}
