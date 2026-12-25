// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initRevisionAsignacionComponentDom = (root) => {
  const dom = {};
  dom.asignacionRevisor = root.querySelector("#asignacionRevisor");
  dom.asignacionEstado = root.querySelector("#asignacionEstado");
  dom.asignacionFecha = root.querySelector("#asignacionFecha");
  dom.asignacionFechaFinalizacion = root.querySelector("#asignacionFechaFinalizacion");
  return dom;
};

const initRevisionesDetallePageDom = (root) => {
  const dom = {};
  dom.container = root.querySelector("#detalle-revision");
  dom.loading = root.querySelector("#detalleLoading");
  dom.error = root.querySelector("#detalleError");
  dom.content = root.querySelector("#detalleContent");
  dom.revisionModalElement = root.querySelector("#revisionModal");
  dom.revisionForm = root.querySelector("#revisionForm");
  dom.revisionActionInput = root.querySelector("#revisionAction");
  dom.revisionObservationInput = root.querySelector("#revisionObservacion");
  dom.revisionModalTitle = root.querySelector("#revisionModalTitle");
  dom.revisionModalDescription = root.querySelector("#revisionModalDescription");
  dom.revisionModalError = root.querySelector("#revisionModalError");
  dom.approvalVersionStep = root.querySelector("#approvalVersionStep");
  dom.approvalObservationStep = root.querySelector("#approvalObservationStep");
  dom.approvalContinueButton = root.querySelector("#approvalContinueButton");
  dom.approvalBackButton = root.querySelector("#approvalBackButton");
  dom.revisionSubmitButton = root.querySelector("#revisionSubmitButton");
  dom.approvalSummary = root.querySelector("#approvalSummary");
  dom.approvalSummaryTitle = root.querySelector("#approvalSummaryTitle");
  dom.approvalFields = {
    sublineaInvestigacion: root.querySelector("#approvalSublinea"),
    titulo: root.querySelector("#approvalTitulo"),
    objetivoGeneral: root.querySelector("#approvalObjetivoGeneral"),
    objetivosEspecificos: root.querySelector("#approvalObjetivosEspecificos"),
    alcance: root.querySelector("#approvalAlcance")
  };
  dom.approvalDocumentName = root.querySelector("#approvalDocumentoActual");
  dom.approvalDownloadButton = root.querySelector("#approvalDownloadButton");
  dom.historialContainerElement = root.querySelector("#historialContainer");
  dom.appRoot = root.querySelector("#app[data-page=\"revisionesDetallePage\"]");
  dom.components = { revisionAsignacionComponent: initRevisionAsignacionComponentDom(root), revisionPropuestaComponent: initRevisionPropuestaComponentDom(root), revisionParticipantesComponent: initRevisionParticipantesComponentDom(root), revisionVersionesComponent: initRevisionVersionesComponentDom(root), revisionHistorialComponent: initRevisionHistorialComponentDom(root) };
  return dom;
};

const initRevisionHistorialComponentDom = (root) => {
  const dom = {};
  dom.historialContainer = root.querySelector("#historialContainer");
  return dom;
};

const initRevisionParticipantesComponentDom = (root) => {
  const dom = {};
  dom.participantesContainer = root.querySelector("#participantesContainer");
  return dom;
};

const initRevisionPropuestaComponentDom = (root) => {
  const dom = {};
  dom.propuestaId = root.querySelector("#propuestaId");
  dom.propuestaCiclo = root.querySelector("#propuestaCiclo");
  dom.propuestaFechaRegistro = root.querySelector("#propuestaFechaRegistro");
  dom.propuestaEstado = root.querySelector("#propuestaEstado");
  dom.propuestaPiloto = root.querySelector("#propuestaPiloto");
  return dom;
};

const initRevisionVersionesComponentDom = (root) => {
  const dom = {};
  dom.versionesContainer = root.querySelector("#versionesContainer");
  return dom;
};

export default { initRevisionAsignacionComponentDom, initRevisionesDetallePageDom, initRevisionHistorialComponentDom, initRevisionParticipantesComponentDom, initRevisionPropuestaComponentDom, initRevisionVersionesComponentDom };
