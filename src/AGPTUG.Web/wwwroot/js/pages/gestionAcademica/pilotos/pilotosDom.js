// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initPilotoDetailComponentDom = (root) => {
  const dom = {};
  dom.modalElement = root.querySelector("#pilotoDetalleModal");
  dom.ciclosVigenciaContainerElement = root.querySelector("#ciclosVigenciaContainer");
  dom.propuestaOriginalContainerElement = root.querySelector("#propuestaOriginalContainer");
  dom.propuestasDerivadasContainerElement = root.querySelector("#propuestasDerivadasContainer");
  dom.propuestasDerivadasCountElement = root.querySelector("#propuestasDerivadasCount");
  dom.propuestasDerivadasEmptyElement = root.querySelector("#propuestasDerivadasEmpty");
  dom.bySelector = {
    "#pilotoDetalleSubtitle": root.querySelector("#pilotoDetalleSubtitle"),
    "#detalleCicloInicio": root.querySelector("#detalleCicloInicio"),
    "#detalleFechaCreacion": root.querySelector("#detalleFechaCreacion"),
    "#detalleActivo": root.querySelector("#detalleActivo"),
    "#detalleVigencia": root.querySelector("#detalleVigencia")
  };
  return dom;
};

const initPilotosFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#searchInput");
  dom.vigenciaFilter = root.querySelector("#vigenciaFilter");
  dom.resetFiltersButton = root.querySelector("#resetFiltersButton");
  return dom;
};

const initPilotosListComponentDom = (root) => {
  const dom = {};
  dom.pilotoContainer = root.querySelector("#pilotoContainer");
  dom.pilotoTemplate = root.querySelector("#pilotoTemplate");
  dom.emptyStateContainer = root.querySelector("#emptyState");
  dom.pilotosCount = root.querySelector("#pilotosCount");
  return dom;
};

const initPilotosPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"pilotosPage\"]");
  dom.components = { pilotoFilter: initPilotosFilterComponentDom(root), pilotoList: initPilotosListComponentDom(root), pilotoDetail: initPilotoDetailComponentDom(root) };
  return dom;
};

export default { initPilotoDetailComponentDom, initPilotosFilterComponentDom, initPilotosListComponentDom, initPilotosPageDom };
