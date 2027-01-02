// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initDetallePropuestaPageDom = (root) => {
  const app = root.querySelector("#app");
  return {
    app,
    status: app?.querySelector("#detallePropuestaEstado"),
    content: app?.querySelector("#detallePropuestaContenido"),
    principal: app?.querySelector("#detallePropuestaPrincipal"),
    fichaTemplate: app?.querySelector("#detallePropuestaFicha"),
    versionTemplate: app?.querySelector("#detallePropuestaVersion"),
    browser: app?.ownerDocument.defaultView,
  };
};

const validateDetallePropuestaPageDom = ({ status, content, principal, fichaTemplate, versionTemplate, browser }) => {
  if (!status || !content || !principal || !browser || !fichaTemplate?.content?.querySelector("article[id]")) {
    return false;
  }

  const fichaSelectors = [
    "[data-ficha-etiqueta] span", "[data-ficha-encabezado]", "[data-ficha-enlace]",
    "[data-ficha-navegacion]", "[data-vigencia-etiqueta]", "[data-historial]",
    "[data-versiones-titulo]", "[data-versiones]", '[data-field="ciclo"]',
    '[data-field="registro"]', '[data-field="vigencia"]', '[data-field="participantes"]',
  ];
  const versionSelectors = [
    "button", ".accordion-collapse", '[data-field="general"]',
    '[data-field="especificos"]', '[data-field="alcance"]',
  ];
  const hasFicha = fichaSelectors.every((selector) => principal.querySelector(selector));
  const hasVersion = versionSelectors.every((selector) => versionTemplate?.content?.querySelector(selector));
  return hasFicha && hasVersion;
};

const createAntecedenteCard = ({ fichaTemplate, principal }) => {
  const card = fichaTemplate.content.cloneNode(true).querySelector("article");
  if (card) card.append(...principal.cloneNode(true).children);
  return card;
};

const initCrearPropuestaPageDom = (root) => {
  const dom = {};
  dom.appRoot = root.querySelector('#app[data-page="crearPropuestaPage"]');
  dom.components = {
    propuestaFormComponent: initPropuestaFormComponentDom(root),
  };
  return dom;
};

const initEditarPropuestaPageDom = (root) => {
  const dom = {};
  dom.app = root.querySelector("#app");
  dom.appRoot = root.querySelector('#app[data-page="editarPropuestaPage"]');
  dom.components = {
    propuestaFormComponent: initPropuestaFormComponentDom(root),
  };
  return dom;
};

const initEstudianteSelectorModalDom = (root) => {
  const dom = {};
  dom.modalElement = root.querySelector("#estudianteSelectorModal");
  dom.searchInput = dom.modalElement?.querySelector("#buscarEstudiante");
  dom.clearButton = dom.modalElement?.querySelector(
    "#limpiarBusquedaEstudiante",
  );
  dom.loading = dom.modalElement?.querySelector("#estudianteSearchLoading");
  dom.initial = dom.modalElement?.querySelector("#estudianteSearchInitial");
  dom.results = dom.modalElement?.querySelector("#estudianteSearchResults");
  dom.empty = dom.modalElement?.querySelector("#estudianteSearchEmpty");
  dom.error = dom.modalElement?.querySelector("#estudianteSearchError");
  dom.estudiante2Element = root.querySelector("#estudiante2");
  dom.estudiante1Element = root.querySelector("#estudiante1");
  dom.dataEstudianteTargetElement = root.querySelectorAll(
    "[data-estudiante-target]",
  );
  dom.bySelector = {
    "#estudiante1": dom.estudiante1Element,
    "#estudiante2": dom.estudiante2Element,
  };
  return dom;
};

const initPilotoSelectorModalDom = (root) => {
  const dom = {};
  dom.modalElement = root.querySelector("#pilotoSelectorModal");
  dom.searchInput = dom.modalElement?.querySelector("#buscarPiloto");
  dom.clearButton = dom.modalElement?.querySelector("#limpiarBusquedaPiloto");
  dom.initial = dom.modalElement?.querySelector("#pilotoSearchInitial");
  dom.loading = dom.modalElement?.querySelector("#pilotoSearchLoading");
  dom.results = dom.modalElement?.querySelector(
    "#pilotoSearchResults",
  );
  dom.empty = dom.modalElement?.querySelector("#pilotoSearchEmpty");
  dom.error = dom.modalElement?.querySelector("#pilotoSearchError");
  dom.pilotoAnterior = root.querySelector("#pilotoAnterior");
  dom.buscarPilotoButtonElement = root.querySelector("#buscarPilotoButton");
  return dom;
};

const initPropuestaFiltersComponentDom = (root) => {
  const dom = {};
  dom.searchInput = root.querySelector("#searchInput");
  dom.vigenciaFilter = root.querySelector("#vigenciaFilter");
  dom.antecedenteFilter = root.querySelector("#antecedenteFilter");
  dom.resetFiltersButton = root.querySelector("#resetFiltersButton");
  return dom;
};

const initPropuestaFormComponentDom = (root) => {
  const dom = {};
  dom.form = root.querySelector("#propuestaForm");
  dom.estudiante1 = dom.form?.querySelector("#estudiante1");
  dom.estudiante2 = dom.form?.querySelector("#estudiante2");
  dom.lineaInvestigacion = dom.form?.querySelector("#lineaInvestigacion");
  dom.sublineaInvestigacion = dom.form?.querySelector("#sublineaInvestigacion");
  dom.propuestaTitulo = dom.form?.querySelector("#propuestaTitulo");
  dom.objetivoGeneral = dom.form?.querySelector("#objetivoGeneral");
  dom.objetivosEspecificos = dom.form?.querySelector("#objetivosEspecificos");
  dom.alcance = dom.form?.querySelector("#alcance");
  dom.tieneDocenteAuspiciante = dom.form?.querySelector(
    "#tieneDocenteAuspiciante",
  );
  dom.docenteAuspicia = dom.form?.querySelector("#docenteAuspicia");
  dom.docenteAuspicianteGroup = dom.form?.querySelector(
    "#docenteAuspicianteGroup",
  );
  dom.esProyectoFci = dom.form?.querySelector("#esProyectoFci");
  dom.nombreFci = dom.form?.querySelector("#nombreFci");
  dom.nombreFciGroup = dom.form?.querySelector("#nombreFciGroup");
  dom.esPiloto = dom.form?.querySelector("#esPiloto");
  dom.pilotoAnterior = dom.form?.querySelector("#pilotoAnterior");
  dom.quitarEstudiante2Button = dom.form?.querySelector("#quitarEstudiante2Button");
  dom.quitarPilotoButton = dom.form?.querySelector("#quitarPilotoButton");
  dom.pilotoAntecedenteGroup = dom.form?.querySelector(
    "#pilotoAntecedenteGroup",
  );
  dom.buscarPilotoButton = dom.form?.querySelector("#buscarPilotoButton");
  dom.saveButton = dom.form?.querySelector("#guardarPropuestaButton");
  dom.components = {
    estudianteSelectorModal: initEstudianteSelectorModalDom(root),
    pilotoSelectorModal: initPilotoSelectorModalDom(root),
  };
  return dom;
};

const initPropuestasListComponentDom = (root) => {
  const dom = {};
  dom.propuestasContainer = root.querySelector("#propuestasContainer");
  dom.propuestaTemplate = root.querySelector("#propuestaTemplate");
  dom.emptyStateContainer = root.querySelector("#propuestasEmptyState");
  return dom;
};

const initPropuestasPageDom = (root) => {
  const dom = {};
  dom.refreshPropuestasButtonElement = root.querySelector(
    "#refreshPropuestasButton",
  );
  dom.appRoot = root.querySelector('#app[data-page="propuestasPage"]');
  dom.components = {
    propuestasListComponent: initPropuestasListComponentDom(root),
    propuestaFiltersComponent: initPropuestaFiltersComponentDom(root),
  };
  return dom;
};

export default {
  initDetallePropuestaPageDom,
  validateDetallePropuestaPageDom,
  createAntecedenteCard,
  initCrearPropuestaPageDom,
  initEditarPropuestaPageDom,
  initEstudianteSelectorModalDom,
  initPilotoSelectorModalDom,
  initPropuestaFiltersComponentDom,
  initPropuestaFormComponentDom,
  initPropuestasListComponentDom,
  initPropuestasPageDom,
};
