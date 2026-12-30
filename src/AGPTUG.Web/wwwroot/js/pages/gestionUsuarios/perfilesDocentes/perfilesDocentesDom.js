// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initCrearPerfilDocentePageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"crearPerfilDocentePage\"]");
  dom.components = {
    perfilDocenteForm: initPerfilDocenteFormComponentDom(root),
    usuarioSelectorModal: initUsuarioSelectorModalDom(root)
  };
  return dom;
};

const initUsuarioSelectorModalDom = (root) => {
  const modalElement = root.querySelector("#usuarioSelectorModal");
  return {
    modalElement,
    openButton: root.querySelector("#buscarPersonaButton"),
    personaSelect: root.querySelector("#personaSelect"),
    searchInput: modalElement?.querySelector("#buscarUsuario"),
    clearButton: modalElement?.querySelector("#limpiarBusquedaUsuario"),
    loading: modalElement?.querySelector("#usuarioSearchLoading"),
    initial: modalElement?.querySelector("#usuarioSearchInitial"),
    results: modalElement?.querySelector("#usuarioSearchResults"),
    empty: modalElement?.querySelector("#usuarioSearchEmpty"),
    error: modalElement?.querySelector("#usuarioSearchError")
  };
};

const initEditarPerfilDocentePageDom = (root) => {
  const dom = {};
  dom.app = root.querySelector("#app");
  dom.appRoot = root.querySelector("#app[data-page=\"editarPerfilDocentePage\"]");
  dom.components = { perfilDocenteForm: initPerfilDocenteFormComponentDom(root) };
  return dom;
};

const initPerfilDocenteFormComponentDom = (root) => {
  const dom = {};
  dom.form = root.querySelector("#perfilDocenteForm");
  dom.perfilDocenteIdInput = root.querySelector("#perfilDocenteId");
  dom.personaSelect = root.querySelector("#personaSelect");
  dom.perfilInactivoNotice = root.querySelector("#perfilInactivoNotice");
  dom.tituloTercerNivelInput = root.querySelector("#tituloTercerNivelInput");
  dom.tituloCuartoNivelInput = root.querySelector("#tituloCuartoNivelInput");
  dom.tipoTrabajoSelect = root.querySelector("#tipoTrabajoSelect");
  dom.areasConocimientoSelect = root.querySelector("#areasConocimientoSelect");
  dom.saveButton = root.querySelector("#savePerfilDocenteButton");
  return dom;
};

const initPerfilesDocentesFilterComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#searchInput");
  dom.resetFiltersButton = root.querySelector("#resetFiltersButton");
  return dom;
};

const initPerfilesDocentesListComponentDom = (root) => {
  const dom = {};
  dom.perfilDocenteContainer = root.querySelector("#perfilDocenteContainer");
  dom.perfilDocenteTemplate = root.querySelector("#perfilDocenteTemplate");
  dom.emptyStateContainer = root.querySelector("#emptyState");
  return dom;
};

const initPerfilesDocentesPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"perfilesDocentesPage\"]");
  dom.components = { perfilDocenteFilter: initPerfilesDocentesFilterComponentDom(root), perfilDocenteList: initPerfilesDocentesListComponentDom(root) };
  return dom;
};

export default { initCrearPerfilDocentePageDom, initEditarPerfilDocentePageDom, initPerfilDocenteFormComponentDom, initPerfilesDocentesFilterComponentDom, initPerfilesDocentesListComponentDom, initPerfilesDocentesPageDom };
