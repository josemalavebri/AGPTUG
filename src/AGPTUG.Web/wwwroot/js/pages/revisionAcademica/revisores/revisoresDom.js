// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initRevisorDetailComponentDom = (root) => {
  const dom = {};
  dom.revisorDetailContentElement = root.querySelector("#revisorDetailContent");
  return dom;
};

const initRevisoresPageDom = (root) => {
  const dom = {};
  dom.revisorSearchElement = root.querySelector("#revisorSearch");
  dom.revisorCargaFilterElement = root.querySelector("#revisorCargaFilter");
  dom.revisoresTableBodyElement = root.querySelector("#revisoresTableBody");
  dom.retryRevisoresElement = root.querySelector("#retryRevisores");
  dom.revisorDetailModalElement = root.querySelector("#revisorDetailModal");
  dom.appRoot = root.querySelector("#app[data-page=\"revisoresPage\"]");
  dom.components = { revisorTable: initRevisoresTableComponentDom(root), revisorSummary: initRevisorSummaryComponentDom(root), revisorDetail: initRevisorDetailComponentDom(root) };
  return dom;
};

const initRevisoresTableComponentDom = (root) => {
  const dom = {};
  dom.revisoresTableBodyElement = root.querySelector("#revisoresTableBody");
  dom.revisoresEmptyStateElement = root.querySelector("#revisoresEmptyState");
  dom.revisoresErrorStateElement = root.querySelector("#revisoresErrorState");
  dom.revisoresErrorMessageElement = root.querySelector("#revisoresErrorMessage");
  dom.revisoresCountElement = root.querySelector("#revisoresCount");
  return dom;
};

const initRevisorSummaryComponentDom = (root) => {
  const dom = {};
  dom.totalRevisoresElement = root.querySelector("#totalRevisores");
  dom.totalAsignacionesElement = root.querySelector("#totalAsignaciones");
  dom.totalRevisionesPendientesElement = root.querySelector("#totalRevisionesPendientes");
  dom.totalRevisionesEnProcesoElement = root.querySelector("#totalRevisionesEnProceso");
  return dom;
};

export default { initRevisorDetailComponentDom, initRevisoresPageDom, initRevisoresTableComponentDom, initRevisorSummaryComponentDom };
