// ======================================================
// IMPORTACIONES
// ======================================================

import {
  createOption,
  renderOptions,
  renderBusyButtonHtml,
} from "../../../components/ui/forms/formControls.js";
import estudianteSelectorModal from "./estudianteSelectorModal.js";
import pilotoSelectorModal from "./pilotoSelectorModal.js";
import errors from "../../../infrastructure/errors.js";

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};

const initializeState = (context) => {
  context.state.documento = null;
  context.state.pilotReadonly = false;
  context.state.defaultButtonHtml = context.dom.saveButton.innerHTML;
  return true;
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return (
    Boolean(
      dom &&
      dom.estudiante1 &&
      dom.tieneDocenteAuspiciante &&
      dom.esProyectoFci &&
      dom.form &&
      dom.estudiante2 &&
      dom.sublineaInvestigacion &&
      dom.propuestaTitulo &&
      dom.objetivoGeneral &&
      dom.objetivosEspecificos &&
      dom.alcance &&
      dom.docenteAuspicia &&
      dom.nombreFci &&
      dom.esPiloto &&
      dom.pilotoAnterior &&
      dom.pilotoAntecedenteGroup &&
      dom.buscarPilotoButton &&
      dom.saveButton,
    ) &&
    estudianteSelectorModal.validateDom(
      dom.components.estudianteSelectorModal,
    ) &&
    pilotoSelectorModal.validateDom(dom.components.pilotoSelectorModal)
  );
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const getSelectValue = (context, select) => {
  return select?.value ? Number(select.value) : null;
};

const populateSelect = (select, items, placeholder) => {
  const options = items.map(({ id, nombre }) => ({ value: id, label: nombre }));
  return renderOptions(select, options, {
    placeholder: { label: placeholder },
  });
};

const validate = (context) => {
  context.dom.form.classList.add("was-validated");
  updateConditionalFields(context);
  const student1Id = context.dom.estudiante1.value;
  const student2Id = context.dom.estudiante2.value;
  const validStudents =
    Boolean(student1Id) && (!student2Id || student1Id !== student2Id);
  return context.dom.form.checkValidity() && validStudents;
};

const getFormData = (context) => {
  const estudiantesIds = [
    getSelectValue(context, context.dom.estudiante1),
    getSelectValue(context, context.dom.estudiante2),
  ].filter((id) => id !== null);
  return {
    estudiantesIds,
    esPiloto: context.dom.esPiloto.checked,
    propuestaPilotoAntecedenteId: context.dom.esPiloto.checked
      ? null
      : getSelectValue(context, context.dom.pilotoAnterior),
    sublineaInvestigacionId: getSelectValue(
      context,
      context.dom.sublineaInvestigacion,
    ),
    tieneDocenteAuspiciante: context.dom.tieneDocenteAuspiciante.checked,
    docenteAuspicia: context.dom.tieneDocenteAuspiciante.checked
      ? context.dom.docenteAuspicia.value.trim()
      : "",
    esProyectoFci: context.dom.esProyectoFci.checked,
    nombreFci: context.dom.esProyectoFci.checked
      ? context.dom.nombreFci.value.trim()
      : null,
    titulo: context.dom.propuestaTitulo.value.trim(),
    objetivoGeneral: context.dom.objetivoGeneral.value.trim(),
    objetivosEspecificos: context.dom.objetivosEspecificos.value.trim(),
    alcance: context.dom.alcance.value.trim(),
    documento: context.state.documento,
  };
};

const reset = (context) => {
  context.state.documento = null;
  context.dom.form.reset();
  context.dom.form.classList.remove("was-validated");
  setSubmitting(context, false);
  estudianteSelectorModal.reset(context.components.estudianteSelector);
  pilotoSelectorModal.reset(context.components.pilotoSelector);
  updateConditionalFields(context);
  updateStudentOptions(context);
  return true;
};

const setSublineas = (context, sublineas = []) => {
  populateSelect(
    context.dom.sublineaInvestigacion,
    sublineas,
    "Seleccione una sublínea",
  );
  return true;
};

const setStudents = (context, estudiantes = []) => {
  const options = estudiantes.map((estudiante) => ({
    id: estudiante.id,
    nombre:
      `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""} - ${estudiante.cedula ?? ""}`.trim(),
  }));
  populateSelect(context.dom.estudiante1, options, "Seleccione un estudiante");
  populateSelect(context.dom.estudiante2, options, "Seleccione un estudiante");
  return true;
};

const setData = (context, propuesta) => {
  const version =
    propuesta.versionActual ??
    propuesta.versiones?.find((item) => item.esActual) ??
    propuesta;
  const participantes = propuesta.participantes ?? [];
  [context.dom.estudiante1, context.dom.estudiante2].forEach(
    (select, index) => {
      const participante = participantes[index];
      const id =
        participante?.estudianteId ??
        participante?.id ??
        propuesta.estudiantesIds?.[index];
      if (
        id &&
        !Array.from(select.options).some(
          (option) => Number(option.value) === Number(id),
        )
      ) {
        const option = createOption(
          context.dependencies.root,
          String(id),
          `${participante?.nombres ?? "Estudiante"} ${participante?.apellidos ?? ""}`.trim(),
        );
        select.appendChild(option);
      }
      select.value = id ? String(id) : "";
    },
  );
  context.dom.sublineaInvestigacion.value = String(
    version.sublineaInvestigacionId ?? "",
  );
  context.dom.propuestaTitulo.value = version.titulo ?? "";
  context.dom.objetivoGeneral.value = version.objetivoGeneral ?? "";
  context.dom.objetivosEspecificos.value = version.objetivosEspecificos ?? "";
  context.dom.alcance.value = version.alcance ?? "";
  context.dom.tieneDocenteAuspiciante.checked = Boolean(
    version.tieneDocenteAuspiciante,
  );
  context.dom.docenteAuspicia.value = version.docenteAuspicia ?? "";
  context.dom.esProyectoFci.checked = Boolean(version.esProyectoFci);
  context.dom.nombreFci.value = version.nombreFci ?? "";
  context.dom.esPiloto.checked = propuesta.esPiloto === true;
  if (
    propuesta.propuestaPilotoAntecedenteId &&
    !Array.from(context.dom.pilotoAnterior.options).some(
      (option) =>
        Number(option.value) === propuesta.propuestaPilotoAntecedenteId,
    )
  ) {
    context.dom.pilotoAnterior.appendChild(
      createOption(
        context.dependencies.root,
        String(propuesta.propuestaPilotoAntecedenteId),
        `Piloto #${propuesta.propuestaPilotoAntecedenteId}`,
      ),
    );
  }
  context.dom.pilotoAnterior.value = String(
    propuesta.propuestaPilotoAntecedenteId ?? "",
  );
  context.state.documento = version.documento ?? propuesta.documento ?? null;
  updateConditionalFields(context);
  updateStudentOptions(context);
  return true;
};

const showServerErrors = (context, error) => {
  return context.dependencies.showValidationErrors(context.dom.form, error, {
    estudiantesIds: context.dom.estudiante1,
    esPiloto: context.dom.esPiloto,
    propuestaPilotoAntecedenteId: context.dom.pilotoAnterior,
    sublineaInvestigacionId: context.dom.sublineaInvestigacion,
    docenteAuspicia: context.dom.docenteAuspicia,
    nombreFci: context.dom.nombreFci,
    titulo: context.dom.propuestaTitulo,
    objetivoGeneral: context.dom.objetivoGeneral,
    objetivosEspecificos: context.dom.objetivosEspecificos,
    alcance: context.dom.alcance,
  });
};
// ======================================================
// RENDERIZADO
// ======================================================

const setSubmitting = (context, isSubmitting) => {
  return renderBusyButtonHtml(
    context.dom.saveButton,
    isSubmitting,
    context.state.defaultButtonHtml,
    `<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Guardando...`,
  );
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const updateStudentOptions = (context) => {
  if (!context.dom.estudiante1 || !context.dom.estudiante2) return false;
  const selectedStudentId = context.dom.estudiante1.value;
  Array.from(context.dom.estudiante2.options).forEach((option) => {
    if (!option.value) return;
    option.disabled = option.value === selectedStudentId;
  });
  if (context.dom.estudiante2.value === selectedStudentId) {
    context.dom.estudiante2.value = "";
  }
  return true;
};

const updateConditionalFields = (context) => {
  const hasSponsor = context.dom.tieneDocenteAuspiciante.checked;
  const isFciProject = context.dom.esProyectoFci.checked;
  context.dom.docenteAuspicianteGroup?.classList.toggle("d-none", !hasSponsor);
  context.dom.docenteAuspicia.required = hasSponsor;
  if (!hasSponsor) {
    context.dom.docenteAuspicia.value = "";
  }
  context.dom.nombreFciGroup?.classList.toggle("d-none", !isFciProject);
  context.dom.nombreFci.required = isFciProject;
  if (!isFciProject) {
    context.dom.nombreFci.value = "";
  }
  const isPilot = context.dom.esPiloto.checked;
  if (isPilot) context.dom.pilotoAnterior.value = "";
  context.dom.pilotoAnterior.disabled = isPilot || context.state.pilotReadonly;
  context.dom.buscarPilotoButton.disabled =
    isPilot || context.state.pilotReadonly;
  context.dom.pilotoAntecedenteGroup.classList.toggle("opacity-50", isPilot);
  return true;
};

const setPilotReadonly = (context) => {
  context.state.pilotReadonly = true;
  context.dom.esPiloto.disabled = true;
  updateConditionalFields(context);
  return true;
};

const handleStudentSelection = (context, { select, estudiante }) => {
  const otherSelect =
    select === context.dom.estudiante1
      ? context.dom.estudiante2
      : context.dom.estudiante1;
  if (otherSelect.value && Number(otherSelect.value) === estudiante.id) {
    return false;
  }
  const nombre =
    `${estudiante.nombres ?? ""} ${estudiante.apellidos ?? ""}`.trim();
  const option = createOption(
    context.dependencies.root,
    estudiante.id,
    `${nombre} - ${estudiante.cedula ?? ""}`,
  );
  select.replaceChildren(select.options[0], option);
  select.value = String(estudiante.id);
  select.dispatchEvent(new Event("change", { bubbles: true }));
  updateStudentOptions(context);
  return true;
};

const handlePilotoSelection = (context, piloto) => {
  if (!context.dom.pilotoAnterior) return false;
  const option = createOption(
    context.dependencies.root,
    piloto.id,
    piloto.titulo,
  );
  context.dom.pilotoAnterior.replaceChildren(
    context.dom.pilotoAnterior.options[0],
    option,
  );
  context.dom.pilotoAnterior.value = String(piloto.id);
  context.dom.pilotoAnterior.dispatchEvent(
    new Event("change", { bubbles: true }),
  );
  return true;
};

const handleEstudiante1Change = async (context, ...args) => {
  try {
    return await updateStudentOptions(context, ...args);
  } catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleTieneDocenteAuspicianteChange = async (context, ...args) => {
  try {
    return await updateConditionalFields(context, ...args);
  } catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleResetFormFields = async (context) => {
  try {
    estudianteSelectorModal.reset(context.components.estudianteSelector);
    pilotoSelectorModal.reset(context.components.pilotoSelector);
    updateConditionalFields(context);
    updateStudentOptions(context);
    context.dom.form.classList.remove("was-validated");
    return true;
  } catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};

const handleFormReset = async (context) => {
  try {
    requestAnimationFrame(handleResetFormFields.bind(null, context));
    return true;
  } catch (error) {
    return context.onError(errors.normalizeClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initEvents = (context) => {
  initEstudiante1ChangeEvent(context);
  initTieneDocenteAuspicianteChangeEvent(context);
  initEsPilotoChangeEvent(context);
  initEsProyectoFciChangeEvent(context);
  initFormResetEvent(context);
  return true;
};

const initEsPilotoChangeEvent = (context) => {
  context.dom.esPiloto.addEventListener(
    "change",
    handleTieneDocenteAuspicianteChange.bind(null, context),
  );
  return true;
};

const initEstudiante1ChangeEvent = (context) => {
  context.dom.estudiante1?.addEventListener(
    "change",
    handleEstudiante1Change.bind(null, context),
  );
  return true;
};

const initTieneDocenteAuspicianteChangeEvent = (context) => {
  context.dom.tieneDocenteAuspiciante?.addEventListener(
    "change",
    handleTieneDocenteAuspicianteChange.bind(null, context),
  );
  return true;
};

const initEsProyectoFciChangeEvent = (context) => {
  context.dom.esProyectoFci?.addEventListener(
    "change",
    handleTieneDocenteAuspicianteChange.bind(null, context),
  );
  return true;
};

const initFormResetEvent = (context) => {
  context.dom.form.addEventListener(
    "reset",
    handleFormReset.bind(null, context),
  );
  return true;
};
// ======================================================
// INICIALIZACIÓN DE COMPONENTES
// ======================================================

const initComponents = (context) => {
  context.components.estudianteSelector = estudianteSelectorModal.init(
    context.dom.components.estudianteSelectorModal,
    context.dependencies,
    context.onError,
    {
      onSelect: handleStudentSelection.bind(null, context),
    },
  );
  if (!context.components.estudianteSelector) return false;
  context.components.pilotoSelector = pilotoSelectorModal.init(
    context.dom.components.pilotoSelectorModal,
    context.dependencies,
    context.onError,
    {
      onSelect: handlePilotoSelection.bind(null, context),
    },
  );
  if (!context.components.pilotoSelector) return false;
  return true;
};
// ======================================================
// PREPARACIÓN DEL MÓDULO
// ======================================================

const initializeComponent = (context) => {
  if (!context.dom.form) {
    return null;
  }
  initEvents(context);
  updateConditionalFields(context);
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom)) return null;
  if (typeof onError !== "function") return null;
  const context = createContext(dom, dependencies, onError);
  initializeState(context);
  if (!initComponents(context)) return null;
  if (!initializeComponent(context)) return null;
  return context;
};

export default {
  init,
  reset,
  validate,
  showServerErrors,
  getFormData,
  setData,
  setPilotReadonly,
  setSublineas,
  setStudents,
  setSubmitting,
  validateDom,
};
