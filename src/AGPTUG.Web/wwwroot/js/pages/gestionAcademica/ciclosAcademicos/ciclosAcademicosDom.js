// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initCicloAcademicoFormComponentDom = (root) => {
  const dom = {};
  dom.form = root.querySelector("#cicloForm");
  dom.modalElement = root.querySelector("#cicloModal");
  dom.modalTitle = root.querySelector("#cicloModalLabel");
  dom.cicloIdInput = root.querySelector("#cicloId");
  dom.nombreInput = root.querySelector("#nombreInput");
  dom.fechaInicioInput = root.querySelector("#fechaInicioInput");
  dom.fechaFinInput = root.querySelector("#fechaFinInput");
  dom.estadoCicloSelect = root.querySelector("#estadoCicloSelect");
  dom.saveButton = root.querySelector("#saveCicloButton");
  return dom;
};

const initCiclosAcademicosFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#searchInput");
  dom.estadoFilter = root.querySelector("#estadoFilter");
  dom.resetFiltersButton = root.querySelector("#resetFiltersButton");
  return dom;
};

const initCiclosAcademicosListComponentDom = (root) => {
  const dom = {};
  dom.cicloContainer = root.querySelector("#cicloContainer");
  dom.cicloTemplate = root.querySelector("#cicloTemplate");
  dom.emptyStateContainer = root.querySelector("#emptyState");
  return dom;
};

const initCiclosAcademicosPageDom = (root) => {
  const dom = {};
  dom.createCicloButton = root.querySelector("#createCicloButton");
  dom.appRoot = root.querySelector('#app[data-page="ciclosAcademicosPage"]');
  dom.components = {
    cicloFilter: initCiclosAcademicosFilterComponentDom(root),
    cicloList: initCiclosAcademicosListComponentDom(root),
    cicloForm: initCicloAcademicoFormComponentDom(root),
  };
  return dom;
};

export default {
  initCicloAcademicoFormComponentDom,
  initCiclosAcademicosFilterComponentDom,
  initCiclosAcademicosListComponentDom,
  initCiclosAcademicosPageDom,
};
