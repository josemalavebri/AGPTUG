import propuestaService from "../../../services/gestionAcademica/propuestaService.js";
import pilotoService from "../../../services/gestionAcademica/pilotoService.js";
import lineasService from "../../../services/gestionInvestigacion/lineasInvestigacionService.js";
import sublineasService from "../../../services/gestionInvestigacion/sublineasInvestigacionService.js";
import errors from "../../../infrastructure/errors.js";

const addField = (list, label, value) => {
  const term = list.ownerDocument.createElement("dt");
  const description = list.ownerDocument.createElement("dd");
  term.textContent = label;
  description.textContent = value || "Sin información";
  description.className = "text-break";
  description.style.whiteSpace = "pre-line";
  list.append(term, description);
};

const proposalTitle = (propuesta) =>
  propuesta.versionActual?.titulo
  ?? propuesta.versiones?.find((version) => version.esActual)?.titulo
  ?? propuesta.versiones?.[0]?.titulo
  ?? "Propuesta sin título";

const formatDate = (value) => value?.slice(0, 10).split("-").reverse().join("/");

const renderCard = (template, heading, propuesta, piloto, catalogs) => {
  const fragment = template.content.cloneNode(true);
  fragment.querySelector("h2").textContent = heading;
  const list = fragment.querySelector("dl");
  const version = propuesta.versionActual;
  const sublinea = catalogs.sublineas.find((item) => item.id === version?.sublineaInvestigacionId);
  const linea = catalogs.lineas.find((item) => item.id === sublinea?.lineaInvestigacionId);

  addField(list, "Título", proposalTitle(propuesta));
  addField(list, "Ciclo académico", propuesta.cicloAcademico);
  if (propuesta.fechaRegistro) addField(list, "Fecha de registro", formatDate(propuesta.fechaRegistro));
  addField(list, "Participantes", (propuesta.participantes ?? [])
    .map(({ nombres, apellidos }) => [nombres, apellidos].filter(Boolean).join(" "))
    .join("\n"));
  if (version) {
    addField(list, "Línea de investigación", linea?.nombre);
    addField(list, "Sublínea de investigación", version.sublineaInvestigacion || sublinea?.nombre);
    addField(list, "Objetivo general", version.objetivoGeneral);
    addField(list, "Objetivos específicos", version.objetivosEspecificos);
    addField(list, "Alcance", version.alcance);
    if (version.tieneDocenteAuspiciante) addField(list, "Docente auspiciante", version.docenteAuspicia);
    if (version.esProyectoFci) addField(list, "Proyecto FCI", version.nombreFci);
    addField(list, "Versión actual", version.numeroVersion?.toString());
  }
  if (propuesta.versiones?.length > 1) {
    addField(list, "Historial de versiones", propuesta.versiones
      .map((item) => `Versión ${item.numeroVersion}: ${item.titulo}`).join("\n"));
  }
  if (piloto) {
    addField(list, "Ciclo de inicio del piloto", piloto.cicloInicio);
    if (piloto.fechaCreacion) addField(list, "Fecha de creación del piloto", formatDate(piloto.fechaCreacion));
    addField(list, "Vigencia", piloto.estadoVigencia);
    addField(list, "Ciclos de vigencia", (piloto.ciclosVigencia ?? [])
      .map((ciclo) => `${ciclo.nombre} (${formatDate(ciclo.fechaInicio)} a ${formatDate(ciclo.fechaFin)})`).join("\n"));
    if (piloto.propuestasDerivadas?.length) {
      addField(list, "Propuestas derivadas", piloto.propuestasDerivadas
        .map((item) => `${proposalTitle(item)} · ${item.cicloAcademico}`).join("\n"));
    }
    const versiones = piloto.propuestaOriginal?.versiones ?? [];
    for (const item of versiones) {
      if (!item.revisiones?.length) continue;
      addField(list, `Revisiones de la versión ${item.numeroVersion}`, item.revisiones.map((revision) =>
        [`${revision.estadoRevision} · ${revision.revisor}`,
          ...(revision.observaciones ?? []).map((observacion) => observacion.contenido)].join("\n")
      ).join("\n\n"));
    }
  }
  return fragment;
};

const init = async ({ root = document, handleError } = {}) => {
  const app = root.querySelector("#app");
  const status = app?.querySelector("#detallePropuestaEstado");
  const content = app?.querySelector("#detallePropuestaContenido");
  const template = app?.querySelector("#detallePropuestaFicha");
  if (!status || !content || !template?.content) return { success: false, reason: "dom" };

  const id = Number(app.dataset.propuestaId);
  if (!Number.isInteger(id) || id <= 0) {
    status.textContent = "El identificador de la propuesta no es válido.";
    return { success: false, handled: true };
  }

  try {
    const propuesta = await propuestaService.getById(id);
    const ownPilot = propuesta.esPiloto ? pilotoService.getDetail(id) : null;
    const [lineas, sublineas, piloto] = await Promise.all([
      lineasService.getAll(), sublineasService.getAll(), ownPilot,
    ]);
    const catalogs = { lineas, sublineas };
    content.append(renderCard(template, propuesta.esPiloto ? "Propuesta piloto" : "Propuesta",
      propuesta, piloto, catalogs));
    status.hidden = true;

    const antecedenteId = propuesta.propuestaPilotoAntecedenteId;
    if (antecedenteId) {
      try {
        const [antecedente, detallePiloto] = await Promise.all([
          propuestaService.getById(antecedenteId), pilotoService.getDetail(antecedenteId),
        ]);
        content.append(renderCard(template, "Piloto antecedente", antecedente, detallePiloto, catalogs));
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
