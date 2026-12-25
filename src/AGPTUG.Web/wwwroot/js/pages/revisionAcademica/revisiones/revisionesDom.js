// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initRevisionesFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#searchInput");
  dom.estadoFilter = root.querySelector("#estadoFilter");
  dom.resetFiltersButton = root.querySelector("#resetFiltersButton");
  return dom;
};

const initRevisionesListComponentDom = (root) => {
  const dom = {};
  dom.revisionTableBody = root.querySelector("#revisionTableBody");
  dom.emptyState = root.querySelector("#emptyState");
  dom.revisionCount = root.querySelector("#revisionCount");
  dom.revisionItemTemplate = root.querySelector("#revisionItemTemplate");
  return dom;
};

const initRevisionesPageDom = (root) => {
  const dom = {};
  dom.app = root.querySelector("#app[data-page=\"revisionesPage\"]");
  dom.revisionTableBody = root.querySelector("#revisionTableBody");
  dom.revisionModalElement = root.querySelector("#revisionStateModal");
  dom.observationInput = root.querySelector("#revisionObservation");
  dom.observationError = root.querySelector("#observationError");
  dom.characterCount = root.querySelector("#observationCharacterCount");
  dom.confirmButton = root.querySelector("#confirmRevisionState");
  dom.modalTitle = root.querySelector("#revisionStateModalLabel");
  dom.modalDescription = root.querySelector("#revisionStateDescription");
  dom.approvalModalElement = root.querySelector("#approvalVersionModal");
  dom.approvalPropuestaIdElement = root.querySelector("#approvalPropuestaId");
  dom.approvalVersionActualIdElement = root.querySelector("#approvalVersionActualId");
  dom.components = { revisionesFilterComponent: initRevisionesFilterComponentDom(root), revisionesListComponent: initRevisionesListComponentDom(root) };
  return dom;
};

export default { initRevisionesFilterComponentDom, initRevisionesListComponentDom, initRevisionesPageDom };
