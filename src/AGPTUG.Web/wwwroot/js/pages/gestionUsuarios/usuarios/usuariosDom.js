// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initCrearUsuarioPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"crearUsuarioPage\"]");
  dom.components = {
    usuarioFormulario: initUsuarioFormComponentDom(root),
    perfilDocente: initUsuarioPerfilDocenteComponentDom(root)
  };
  return dom;
};

const initEditarUsuarioPageDom = (root) => {
  const dom = {};
  dom.app = root.querySelector("#app");
  dom.appRoot = root.querySelector("#app[data-page=\"editarUsuarioPage\"]");
  dom.components = { usuarioFormulario: initUsuarioFormComponentDom(root) };
  return dom;
};

const initUsuarioFormComponentDom = (root) => {
  const dom = {};
  dom.form = root.querySelector("#usuarioForm");
  dom.usuarioIdInput = root.querySelector("#usuarioId");
  dom.nombresInput = root.querySelector("#nombresInput");
  dom.apellidosInput = root.querySelector("#apellidosInput");
  dom.cedulaInput = root.querySelector("#cedulaInput");
  dom.correoInput = root.querySelector("#correoInput");
  dom.correoInstitucionalInput = root.querySelector("#correoInstitucionalInput");
  dom.telefonoInput = root.querySelector("#telefonoInput");
  dom.carreraSelect = root.querySelector("#carreraSelect");
  dom.contrasenaInput = root.querySelector("#contrasenaInput");
  dom.passwordGroup = root.querySelector("#passwordGroup");
  dom.rolesSelect = root.querySelector("#rolesSelect");
  dom.saveButton = root.querySelector("#saveUsuarioButton");
  return dom;
};

const initUsuarioPerfilDocenteComponentDom = (root) => ({
  toggle: root.querySelector("#crearPerfilDocenteToggle"),
  fields: root.querySelector("#usuarioPerfilDocenteFields"),
  tituloTercerNivelInput: root.querySelector("#usuarioTituloTercerNivelInput"),
  tituloCuartoNivelInput: root.querySelector("#usuarioTituloCuartoNivelInput"),
  tipoTrabajoSelect: root.querySelector("#usuarioTipoTrabajoSelect"),
  areasConocimientoSelect: root.querySelector("#usuarioAreasConocimientoSelect")
});

const initUsuariosFilterComponentDom = (root, pagination) => {
  const dom = {};
  dom.searchInput = root.querySelector("#searchInput");
  dom.resetFiltersButton = root.querySelector("#resetFiltersButton");
  dom.sortSelect = root.querySelector("#sortFilter");
  dom.perfilDocenteSelect = root.querySelector("#perfilDocenteFilter");
  dom.rolSelect = root.querySelector("#rolFilter");
  dom.pageSizeSelect = pagination?.querySelector("[data-pagination-size]");
  return dom;
};

const initUsuariosListComponentDom = (root) => {
  const dom = {};
  dom.usuarioContainer = root.querySelector("#usuarioContainer");
  dom.usuarioTemplate = root.querySelector("#usuarioTemplate");
  dom.emptyStateContainer = root.querySelector("#emptyState");
  return dom;
};

const initUsuariosPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector("#app[data-page=\"usuariosPage\"]");
  const pagination = dom.appRoot?.querySelector("[data-pagination]");
  dom.components = {
    usuarioFilter: initUsuariosFilterComponentDom(root, pagination),
    pagination: {
      container: pagination?.querySelector("[data-pagination-list]"),
      paginationInfo: pagination?.querySelector("[data-pagination-summary]"),
      navigation: pagination?.querySelector("[data-pagination-nav]")
    },
    usuarioList: initUsuariosListComponentDom(root),
    usuarioDetalle: {
      modalElement: root.querySelector("#usuarioDetalleModal"),
      perfilSection: root.querySelector("#usuarioDetallePerfil"),
      perfilFields: root.querySelector("#usuarioDetallePerfilDatos"),
      sinPerfilNotice: root.querySelector("#usuarioDetalleSinPerfil")
    }
  };
  return dom;
};

export default { initCrearUsuarioPageDom, initEditarUsuarioPageDom, initUsuarioFormComponentDom, initUsuariosFilterComponentDom, initUsuariosListComponentDom, initUsuariosPageDom };
