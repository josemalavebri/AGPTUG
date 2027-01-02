import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import cicloAcademicoService from "../../../services/gestionAcademica/cicloAcademicoService.js";
import pilotoService from "../../../services/gestionAcademica/pilotoService.js";
import errors from "../../../infrastructure/errors.js";

const setField = (card, name, value) => {
  const field = card.querySelector(`[data-field="${name}"]`);
  field.textContent = value || "Sin información";
  field.style.whiteSpace = "pre-line";
};
const formatDate = (value) => value?.slice(0, 10).split("-").reverse().join("/");

const renderVersions = (card, versions, template) => {
  if (!versions?.length) return;

  const accordion = card.querySelector("[data-versiones]");
  accordion.id = `${card.id}Versiones`;
  versions.forEach((version, index) => {
    const item = template.content.cloneNode(true);
    const button = item.querySelector("button");
    const panel = item.querySelector(".accordion-collapse");
    const open = index === 0;
    panel.id = `${accordion.id}-${index + 1}`;
    panel.dataset.bsParent = `#${accordion.id}`;
    panel.classList.toggle("show", open);
    button.classList.toggle("collapsed", !open);
    button.dataset.bsTarget = `#${panel.id}`;
    button.setAttribute("aria-controls", panel.id);
    button.setAttribute("aria-expanded", String(open));
    button.textContent = `Versión ${version.numeroVersion} · ${version.titulo}`;
    setField(item, "general", version.objetivoGeneral);
    setField(item, "especificos", version.objetivosEspecificos);
    setField(item, "alcance", version.alcance);
    accordion.append(item);
  });
  card.querySelector("[data-historial]").hidden = false;
};

const initFichaNavigation = (principal, antecedente) => {
  const browser = principal.ownerDocument.defaultView;
  const principalLink = principal.querySelector("[data-ficha-enlace]");
  const antecedenteLink = antecedente.querySelector("[data-ficha-enlace]");
  principalLink.href = `#${antecedente.id}`;
  principalLink.textContent = "Ver piloto antecedente →";
  antecedenteLink.href = `#${principal.id}`;
  antecedenteLink.textContent = "Propuesta derivada →";
  principal.querySelector("[data-ficha-navegacion]").hidden = false;
  antecedente.querySelector("[data-ficha-navegacion]").hidden = false;

  const showFicha = (moveFocus = false) => {
    const showAntecedente = browser.location.hash === `#${antecedente.id}`;
    principal.hidden = showAntecedente;
    antecedente.hidden = !showAntecedente;
    if (moveFocus) {
      const heading = (showAntecedente ? antecedente : principal).querySelector("[data-ficha-encabezado]");
      heading.tabIndex = -1;
      heading.focus();
    }
  };
  browser.addEventListener("hashchange", () => showFicha(true));
  showFicha();
};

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

const init = async ({ root = document, handleError } = {}) => {
  const app = root.querySelector("#app");
  const status = app?.querySelector("#detallePropuestaEstado");
  const content = app?.querySelector("#detallePropuestaContenido");
  const template = app?.querySelector("#detallePropuestaFicha");
  const versionTemplate = app?.querySelector("#detallePropuestaVersion");
  const principal = app?.querySelector("#detallePropuestaPrincipal");
  if (!status || !content || !principal || !template?.content || !versionTemplate?.content) {
    return { success: false, reason: "dom" };
  }

  const id = Number(app.dataset.propuestaId);
  if (!Number.isInteger(id) || id <= 0) {
    status.textContent = "El identificador de la propuesta no es válido.";
    return { success: false, handled: true };
  }

  try {
    const propuesta = await propuestaService.getById(id);
    const ownPilot = propuesta.esPiloto ? pilotoService.getDetail(id) : null;
    const [piloto, cicloVigente] = await Promise.all([
      ownPilot,
      cicloAcademicoService.getVigente(),
    ]);
    const antecedenteId = propuesta.propuestaPilotoAntecedenteId;
    const antecedenteCard = antecedenteId ? template.content.cloneNode(true).querySelector("article") : null;
    if (antecedenteCard) antecedenteCard.append(...principal.cloneNode(true).children);
    populateCard(principal, propuesta, piloto, cicloVigente, versionTemplate);
    status.hidden = true;

    if (antecedenteCard) {
      try {
        const [antecedente, detallePiloto] = await Promise.all([
          propuestaService.getById(antecedenteId), pilotoService.getDetail(antecedenteId),
        ]);
        populateCard(antecedenteCard, antecedente, detallePiloto, cicloVigente, versionTemplate);
        content.append(antecedenteCard);
        initFichaNavigation(principal, antecedenteCard);
      } catch {
        status.hidden = false;
        status.textContent = "No se pudo cargar el piloto antecedente.";
      }
    }
    return { success: true };
  } catch (error) {
    status.textContent = "No se pudo cargar el detalle de la propuesta.";
    return handleError(errors.normalizeClientError(error));
  }
};

export default { init };
