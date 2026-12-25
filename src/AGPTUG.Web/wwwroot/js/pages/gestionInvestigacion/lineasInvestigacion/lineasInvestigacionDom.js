// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initLineaInvestigacionFormComponentDom = (root) => {
  const dom = {};
  dom.form = root.querySelector("#lineaForm");
  dom.modalElement = root.querySelector("#lineaFormModal");
  dom.modalTitle = root.querySelector("#lineaFormModalTitle");
  dom.idInput = root.querySelector("#lineaId");
  dom.nombreInput = root.querySelector("#lineaNombre");
  dom.descripcionInput = root.querySelector("#lineaDescripcion");
  dom.saveButton = root.querySelector("#saveLineaButton");
  return dom;
};

const initLineasInvestigacionFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#lineaSearchInput");
  dom.resetFiltersButton = root.querySelector("#resetLineasFiltersButton");
  return dom;
};

const initLineasInvestigacionListComponentDom = (root) => {
  const dom = {};
  dom.tableBody = root.querySelector("#lineasTableBody");
  dom.rowTemplate = root.querySelector("#lineaRowTemplate");
  dom.countElement = root.querySelector("#lineasCount");
  dom.emptyState = root.querySelector("#lineasEmptyState");
  dom.components = { sublineasList: initSublineasInvestigacionListComponentDom(root) };
  return dom;
};

const initLineasInvestigacionPageDom = (root) => {
  const dom = {};
  dom.createLineaButton = root.querySelector("#createLineaButton");
  dom.createSublineaButton = root.querySelector("#createSublineaButton");
  dom.lineasTableBodyElement = root.querySelector("#lineasTableBody");
  dom.lineaFormElement = root.querySelector("#lineaForm");
  dom.sublineaFormElement = root.querySelector("#sublineaForm");
  dom.appRoot = root.querySelector("#app[data-page=\"lineasInvestigacionPage\"]");
  dom.components = { lineasFilter: initLineasInvestigacionFilterComponentDom(root), lineasList: initLineasInvestigacionListComponentDom(root), lineaForm: initLineaInvestigacionFormComponentDom(root), sublineaForm: initSublineaInvestigacionFormComponentDom(root) };
  return dom;
};

const initSublineaInvestigacionFormComponentDom = (root) => {
  const dom = {};
  dom.form = root.querySelector("#sublineaForm");
  dom.modalElement = root.querySelector("#sublineaFormModal");
  dom.modalTitle = root.querySelector("#sublineaFormModalTitle");
  dom.idInput = root.querySelector("#sublineaId");
  dom.lineaSelect = root.querySelector("#sublineaLineaId");
  dom.nombreInput = root.querySelector("#sublineaNombre");
  dom.descripcionInput = root.querySelector("#sublineaDescripcion");
  dom.saveButton = root.querySelector("#saveSublineaButton");
  return dom;
};

const initSublineasInvestigacionListComponentDom = (root) => {
  const dom = {};
  dom.sectionTemplate = root.querySelector("#sublineasSectionTemplate");
  dom.rowTemplate = root.querySelector("#sublineaRowTemplate");
  return dom;
};

export default { initLineaInvestigacionFormComponentDom, initLineasInvestigacionFilterComponentDom, initLineasInvestigacionListComponentDom, initLineasInvestigacionPageDom, initSublineaInvestigacionFormComponentDom, initSublineasInvestigacionListComponentDom };
