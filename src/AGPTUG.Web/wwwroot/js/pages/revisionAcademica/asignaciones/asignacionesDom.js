// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initAsignacionesListComponentDom = (root) => {
  const dom = {};
  dom.tableBody = root.querySelector("#proposalTable");
  dom.searchInput = root.querySelector("#searchInput");
  dom.countElement = root.querySelector("#recordCount");
  dom.proposalCount = root.querySelector("#proposalCount");
  dom.emptyState = root.querySelector("#proposalEmptyState");
  return dom;
};

const initAsignacionesPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"asignacionesPage\"]");
  dom.components = { asignacionesListComponent: initAsignacionesListComponentDom(root) };
  return dom;
};

const initAsignarRevisorPageDom = (root) => {
  const dom = {};
  dom.app = root.querySelector("#app");
  dom.elements = {
    loading: root.querySelector("#assignmentLoading"),
    content: root.querySelector("#assignmentContent"),
    error: root.querySelector("#assignmentError"),
    errorMessage: root.querySelector("#assignmentErrorMessage"),
    errorBackLink: root.querySelector("#assignmentErrorBack"),
    backLink: root.querySelector("#backToAssignments"),
    search: root.querySelector("#buscarRevisor"),
    workType: root.querySelector("#filtroTipoTrabajoTitulacion"),
    career: root.querySelector("#filtroCarrera"),
    area: root.querySelector("#filtroAreaConocimiento"),
    detailModal: root.querySelector("#reviewerDetailsModal"),
    detailModalTitle: root.querySelector("#reviewerDetailsModalTitle"),
    detailModalSubtitle: root.querySelector("#reviewerDetailsModalSubtitle"),
    detailModalContent: root.querySelector("#reviewerDetailsModalContent"),
    total: root.querySelector("#totalRevisores"),
    tableBody: root.querySelector("#revisoresTableBody"),
    emptyState: root.querySelector("#revisoresEmptyState"),
    missingProfileNotice: root.querySelector("#missingProfileNotice"),
    selectedReviewer: root.querySelector("#revisorSeleccionado"),
    assignButton: root.querySelector("#btnAsignarRevisor")
  };
  dom.appRoot = root.querySelector("#app[data-page=\"asignarRevisorPage\"]");
  dom.bySelector = {
    "#tituloPropuesta": root.querySelector("#tituloPropuesta"),
    "#sublineaInvestigacion": root.querySelector("#sublineaInvestigacion"),
    "#cicloAcademico": root.querySelector("#cicloAcademico"),
    "#participantesPropuesta": root.querySelector("#participantesPropuesta"),
    "#objetivoGeneral": root.querySelector("#objetivoGeneral"),
    "#objetivosEspecificos": root.querySelector("#objetivosEspecificos"),
    "#alcance": root.querySelector("#alcance"),
    "#docenteAuspicia": root.querySelector("#docenteAuspicia"),
    "#proyectoFci": root.querySelector("#proyectoFci")
  };
  return dom;
};

export default { initAsignacionesListComponentDom, initAsignacionesPageDom, initAsignarRevisorPageDom };
