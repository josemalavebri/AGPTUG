// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initEstudianteFormComponentDom = (root) => {
  const dom = {};
  dom.modalElement = root.querySelector("#estudianteModal");
  dom.form = root.querySelector("#estudianteForm");
  dom.fields = {
    id: root.querySelector("#estudianteId"),
    cedula: root.querySelector("#estudianteCedula"),
    nombres: root.querySelector("#estudianteNombres"),
    apellidos: root.querySelector("#estudianteApellidos"),
    carrera: root.querySelector("#estudianteCarrera"),
    correoPersonal: root.querySelector("#estudianteCorreoPersonal"),
    correoInstitucional: root.querySelector("#estudianteCorreoInstitucional"),
    telefono: root.querySelector("#estudianteTelefono")
  };
  dom.title = root.querySelector("#estudianteModalTitle");
  dom.saveButton = root.querySelector("#saveEstudianteButton");
  return dom;
};

const initEstudiantesFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#estudianteSearch");
  return dom;
};

const initEstudiantesListComponentDom = (root) => {
  const dom = {};
  dom.tableBody = root.querySelector("#estudianteTableBody");
  dom.rowTemplate = root.querySelector("#estudianteRowTemplate");
  dom.countElement = root.querySelector("#estudianteCount");
  dom.emptyState = root.querySelector("#estudianteEmptyState");
  return dom;
};

const initEstudiantesPageDom = (root) => {
  const dom = {};
  dom.createEstudianteButtonElement = root.querySelector("#createEstudianteButton");
  dom.resetFiltersButtonElement = root.querySelector("#resetFiltersButton");
  dom.appRoot = root.querySelector("#app[data-page=\"estudiantesPage\"]");
  dom.components = { estudiantesListComponent: initEstudiantesListComponentDom(root), estudianteFormComponent: initEstudianteFormComponentDom(root), estudiantesFilterComponent: initEstudiantesFilterComponentDom(root) };
  return dom;
};

export default { initEstudianteFormComponentDom, initEstudiantesFilterComponentDom, initEstudiantesListComponentDom, initEstudiantesPageDom };
