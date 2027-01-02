import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import cicloAcademicoService from "../../../services/gestionAcademica/cicloAcademicoService.js";
import pilotoService from "../../../services/gestionAcademica/pilotoService.js";
import errors from "../../../infrastructure/errors.js";
import propuestasDom from "./propuestasDom.js";

// Inicialización y coordinación

const init = async (options = {}) => {
  const context = preparePageContext(options);
  if (!context) {
    return { success: false, reason: "dom" };
  }

  const id = readPropuestaId(context.dom);
  if (id === null) {
    return { success: false, handled: true };
  }

  const result = await loadDetalle(context, id);
  return result;
};

const loadDetalle = async (context, id) => {
  const { dom, dependencies } = context;
  try {
    const { propuesta, piloto, cicloVigente } = await fetchDetalle(dependencies, id);
    const antecedenteId = propuesta.propuestaPilotoAntecedenteId;
    const antecedente = antecedenteId ? propuestasDom.createAntecedenteCard(dom) : null;

    populateCard(dom.principal, propuesta, piloto, cicloVigente, dom.versionTemplate);
    dom.status.hidden = true;

    if (antecedente) {
      await loadAntecedente(context, antecedente, antecedenteId, cicloVigente);
    }

    return { success: true };
  } catch (error) {
    dom.status.textContent = "No se pudo cargar el detalle de la propuesta.";
    const normalizedError = errors.normalizeClientError(error);
    const result = dependencies.handleError(normalizedError);
    return result;
  }
};

const loadAntecedente = async ({ dom, dependencies }, card, id, cicloVigente) => {
  try {
    const [propuesta, piloto] = await fetchAntecedente(dependencies, id);
    populateCard(card, propuesta, piloto, cicloVigente, dom.versionTemplate);
    dom.content.append(card);
    initFichaNavigation(dom.browser, dom.principal, card);
  } catch {
    dom.status.hidden = false;
    dom.status.textContent = "No se pudo cargar el piloto antecedente.";
  }
};

// Dependencias y validación del DOM

const preparePageContext = (options) => {
  const dependencies = getDependencies(options);
  const dom = propuestasDom.initDetallePropuestaPageDom(dependencies.root);
  if (!validateDom(dom)) {
    return null;
  }

  return { dom, dependencies };
};

const readPropuestaId = ({ app, status }) => {
  const id = Number(app.dataset.propuestaId);
  if (!isValidId(id)) {
    status.textContent = "El identificador de la propuesta no es válido.";
    return null;
  }

  return id;
};

const getDependencies = (options) => ({
  root: options.root ?? document,
  propuestaService: options.propuestaService ?? propuestaService,
  pilotoService: options.pilotoService ?? pilotoService,
  cicloAcademicoService: options.cicloAcademicoService ?? cicloAcademicoService,
  handleError: options.handleError,
});

const validateDom = ({ status, content, principal, fichaTemplate, versionTemplate }) => {
  const isComplete = Boolean(status && content && principal && fichaTemplate?.content && versionTemplate?.content);
  return isComplete;
};

// Servicios

const fetchDetalle = async ({ propuestaService, pilotoService, cicloAcademicoService }, id) => {
  const propuesta = await propuestaService.getById(id);
  const [piloto, cicloVigente] = await Promise.all([
    propuesta.esPiloto ? pilotoService.getDetail(id) : null,
    cicloAcademicoService.getVigente(),
  ]);
  return { propuesta, piloto, cicloVigente };
};

const fetchAntecedente = async ({ propuestaService, pilotoService }, id) => {
  const result = await Promise.all([
    propuestaService.getById(id),
    pilotoService.getDetail(id),
  ]);
  return result;
};

// Navegación del navegador

const initFichaNavigation = (browser, principal, antecedente) => {
  configureFichaLink(principal, antecedente, "Ver piloto antecedente →");
  configureFichaLink(antecedente, principal, "Propuesta derivada →");
  browser.addEventListener("hashchange", () => showFicha(browser, principal, antecedente, true));
  showFicha(browser, principal, antecedente);
};

const configureFichaLink = (card, target, text) => {
  const link = card.querySelector("[data-ficha-enlace]");
  link.href = `#${target.id}`;
  link.textContent = text;
  card.querySelector("[data-ficha-navegacion]").hidden = false;
};

const showFicha = (browser, principal, antecedente, moveFocus = false) => {
  const showAntecedente = browser.location.hash === `#${antecedente.id}`;
  principal.hidden = showAntecedente;
  antecedente.hidden = !showAntecedente;
  if (!moveFocus) {
    return;
  }

  const card = showAntecedente ? antecedente : principal;
  const heading = card.querySelector("[data-ficha-encabezado]");
  heading.tabIndex = -1;
  heading.focus();
};

// Renderizado

const populateCard = (card, propuesta, piloto, cicloVigente, versionTemplate) => {
  const label = card.querySelector("[data-ficha-etiqueta]");
  const relation = propuesta.esPiloto ? "Piloto"
    : propuesta.propuestaPilotoAntecedenteId ? "Con piloto antecedente" : "";
  label.querySelector("span").textContent = relation;
  label.hidden = !relation;

  setField(card, "ciclo", propuesta.cicloAcademico);
  setField(card, "registro", formatDate(propuesta.fechaRegistro));
  const vigenciaPropuesta = cicloVigente?.id === propuesta.cicloAcademicoId ? "Vigente" : "No vigente";
  setField(card, "vigencia", piloto ? piloto.estadoVigencia : vigenciaPropuesta);
  if (piloto) {
    card.querySelector("[data-vigencia-etiqueta]").textContent = "Vigencia del piloto";
  }
  setField(card, "participantes", (propuesta.participantes ?? [])
    .map(({ nombres, apellidos }) => [nombres, apellidos].filter(Boolean).join(" "))
    .join("\n"));

  card.querySelector("[data-versiones-titulo]").textContent = propuesta.esPiloto
    ? "Versiones del piloto" : "Versiones de la propuesta";
  renderVersions(card, propuesta.versiones, versionTemplate);
  card.hidden = false;
};

const renderVersions = (card, versions, template) => {
  if (!versions?.length) {
    return;
  }

  const accordion = card.querySelector("[data-versiones]");
  accordion.id = `${card.id}Versiones`;
  versions.forEach((version, index) => {
    accordion.append(renderVersion(template, accordion.id, version, index));
  });
  card.querySelector("[data-historial]").hidden = false;
};

const renderVersion = (template, accordionId, version, index) => {
  const item = template.content.cloneNode(true);
  const button = item.querySelector("button");
  const panel = item.querySelector(".accordion-collapse");
  const open = index === 0;

  panel.id = `${accordionId}-${index + 1}`;
  panel.dataset.bsParent = `#${accordionId}`;
  panel.classList.toggle("show", open);
  button.classList.toggle("collapsed", !open);
  button.dataset.bsTarget = `#${panel.id}`;
  button.setAttribute("aria-controls", panel.id);
  button.setAttribute("aria-expanded", String(open));
  button.textContent = `Versión ${version.numeroVersion} · ${version.titulo}`;

  setField(item, "general", version.objetivoGeneral);
  setField(item, "especificos", version.objetivosEspecificos);
  setField(item, "alcance", version.alcance);
  return item;
};

// Utilidades

const setField = (card, name, value) => {
  const field = card.querySelector(`[data-field="${name}"]`);
  field.textContent = value || "Sin información";
  field.style.whiteSpace = "pre-line";
};
const formatDate = (value) => value?.slice(0, 10).split("-").reverse().join("/");

const isValidId = (id) => Number.isInteger(id) && id > 0;

export default { init };
