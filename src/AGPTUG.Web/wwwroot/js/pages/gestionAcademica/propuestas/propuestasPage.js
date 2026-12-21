import propuestaService from "../../../services/gestionAcademica/propuestaService.js";

import { createPropuestaListComponent } from "./propuestasListComponent.js";
import { createPropuestaFiltersComponent } from "./propuestaFiltersComponent.js";

import alertUI from "../../../components/ui/alert.js";
import { MESSAGES } from "../../../constants/messages.js";

const propuestaList = createPropuestaListComponent();

let propuestas = [];

function matchesSearch(propuesta, termino) {
  if (!termino) return true;

  const participantes = (propuesta.participantes ?? [])
    .map((participante) =>
      [
        participante.nombres,
        participante.apellidos,
        participante.cedula,
        participante.correo,
      ]
        .filter(Boolean)
        .join(" "),
    )
    .join(" ");

  const contenido = [propuesta.titulo, propuesta.cicloAcademico, participantes]
    .filter(Boolean)
    .join(" ")
    .toLowerCase();

  return contenido.includes(termino);
}

function filterPropuestas(filtros) {
  return propuestas.filter((propuesta) => {
    const matchesText = matchesSearch(
      propuesta,
      (filtros.buscar ?? "").trim().toLowerCase(),
    );

    const matchesVigencia =
      !filtros.vigente || String(propuesta.vigente) === filtros.vigente;

    return matchesText && matchesVigencia;
  });
}

function renderPropuestas(filtros = { buscar: "", vigente: "" }) {
  const resultados = filterPropuestas(filtros);

  const emptyMessage =
    propuestas.length === 0
      ? "No hay propuestas registradas."
      : "No hay propuestas que coincidan con los filtros.";

  propuestaList.render(resultados, emptyMessage);
}

const propuestaFilters = createPropuestaFiltersComponent({
  onChange: renderPropuestas,
});

async function loadPropuestas() {
  try {
    propuestaList.showMessage("Cargando propuestas...");

    const response = await propuestaService.getAll();

    propuestas = Array.isArray(response) ? response : (response?.data ?? []);

    renderPropuestas(propuestaFilters.getFilters());
  } catch (error) {
    console.error("Error al cargar propuestas:", error);

    propuestas = [];

    propuestaList.showMessage("No fue posible cargar las propuestas.");

    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.LOAD);
  }
}

async function handleDelete(id) {
  const propuesta = propuestas.find((item) => item.id === id);

  if (!propuesta) return;

  const confirmed = await alertUI.confirm({
    title: "¿Eliminar propuesta?",
    message: `¿Estás seguro de que deseas eliminar la propuesta "${propuesta.titulo}"?`,
    confirmText: "Sí, eliminar",
    cancelText: "Cancelar",
  });

  if (!confirmed) return;

  try {
    await propuestaService.delete(id);

    propuestas = propuestas.filter((item) => item.id !== id);

    renderPropuestas(propuestaFilters.getFilters());

    await alertUI.success("Propuesta eliminada correctamente.");
  } catch (error) {
    console.error("Error al eliminar propuesta:", error);

    await alertUI.error(error.userMessage ?? "No fue posible eliminar la propuesta.");
  }
}

function initEvents() {
  const refreshButton = document.querySelector("#refreshPropuestasButton");

  refreshButton?.addEventListener("click", loadPropuestas);

  propuestaList.initEvents({
    onEdit: (id) => {
      window.location.href = `/Propuesta/EditarPropuesta/${id}`;
    },

    onDelete: handleDelete,
  });
}

async function init() {
  if (!propuestaList || !propuestaFilters) {
    console.error("No se pudieron inicializar los componentes de propuestas.");
    return;
  }

  initEvents();

  await loadPropuestas();
}

export default { init };
