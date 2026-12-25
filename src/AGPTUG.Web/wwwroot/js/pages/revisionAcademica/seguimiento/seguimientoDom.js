// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initSeguimientoPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"seguimientoPage\"]");
  dom.bySelector = {
    "#seguimientoContenido": root.querySelector("#seguimientoContenido"),
    "#sinCicloEmptyState": root.querySelector("#sinCicloEmptyState"),
    "#novedadesContainer": root.querySelector("#novedadesContainer"),
    "#novedadesCount": root.querySelector("#novedadesCount"),
    "#novedadesEmptyState": root.querySelector("#novedadesEmptyState"),
    "#revisionesTableBody": root.querySelector("#revisionesTableBody"),
    "#revisionesEmptyState": root.querySelector("#revisionesEmptyState"),
    "#revisoresTableBody": root.querySelector("#revisoresTableBody"),
    "#revisoresEmptyState": root.querySelector("#revisoresEmptyState")
  };
  return dom;
};

export default { initSeguimientoPageDom };
