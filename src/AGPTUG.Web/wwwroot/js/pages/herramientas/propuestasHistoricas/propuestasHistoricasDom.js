// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initPropuestasHistoricasFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.getElementById("searchInput");
  dom.pageSizeSelect = root.getElementById("pageSizeSelect");
  dom.resetFiltersButton = root.getElementById("resetFiltersButton");
  return dom;
};

const initPropuestasHistoricasListComponentDom = (root) => {
  const dom = {};
  dom.container = root.getElementById("propuestasHistoricasContainer");
  dom.emptyState = root.getElementById("emptyState");
  dom.loadingState = root.getElementById("loadingState");
  dom.resultsCount = root.getElementById("resultsCount");
  return dom;
};

const initPropuestasHistoricasPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"propuestasHistoricasPage\"]");
  dom.components = { filterComponent: initPropuestasHistoricasFilterComponentDom(root), listComponent: initPropuestasHistoricasListComponentDom(root), paginationComponent: initPropuestasHistoricasPaginationComponentDom(root) };
  return dom;
};

const initPropuestasHistoricasPaginationComponentDom = (root) => {
  const dom = {};
  dom.container = root.getElementById("paginationContainer");
  dom.paginationInfo = root.getElementById("paginationInfo");
  return dom;
};

export default { initPropuestasHistoricasFilterComponentDom, initPropuestasHistoricasListComponentDom, initPropuestasHistoricasPageDom, initPropuestasHistoricasPaginationComponentDom };
