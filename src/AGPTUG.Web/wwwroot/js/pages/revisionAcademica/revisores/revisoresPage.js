import revisorService from "../../../services/revisionAcademica/revisores/revisorService.js";

import revisorTable from "./revisoresTableComponent.js";
import revisorSummary from "./revisorSummaryComponent.js";
import revisorDetail from "./revisorDetailComponent.js";

let revisores = [];

const elements = {
  search: null,
  cargaFilter: null,
  tableBody: null,
  retryButton: null,
  detailModal: null,
};

const normalizeText = (value) => {
  return String(value ?? "")
    .trim()
    .toLowerCase();
};

const filterRevisores = () => {
  const search = normalizeText(elements.search.value);
  const carga = elements.cargaFilter.value;

  return revisores.filter((revisor) => {
    const matchesSearch = [
      revisor.nombreCompleto,
      revisor.cedula,
      revisor.correo,
    ].some((value) => normalizeText(value).includes(search));

    const matchesCarga = (() => {
      switch (carga) {
        case "pendientes":
          return revisor.revisionesPendientes > 0;

        case "proceso":
          return revisor.revisionesEnProceso > 0;

        case "finalizadas":
          return revisor.revisionesFinalizadas > 0;

        default:
          return true;
      }
    })();

    return matchesSearch && matchesCarga;
  });
};

const renderRevisores = () => {
  const filteredRevisores = filterRevisores();

  revisorTable.render(filteredRevisores);
  revisorTable.renderCount(filteredRevisores.length);
};

const loadRevisores = async () => {
  revisorTable.renderLoading();

  try {
    const response = await revisorService.getAll();

    revisores = Array.isArray(response) ? response : [];

    revisorSummary.render(revisores);
    renderRevisores();
  } catch (error) {
    console.error("Error al cargar revisores:", error);

    revisorTable.renderError(
      "No fue posible obtener la información de los revisores.",
    );
  }
};

const showRevisorDetail = async (id) => {
  revisorDetail.renderLoading();
  elements.detailModal.show();

  try {
    const revisor = await revisorService.getById(id);

    if (!revisor) {
      throw new Error("No se encontró el revisor solicitado.");
    }

    revisorDetail.render(revisor);
  } catch (error) {
    console.error("Error al consultar el detalle del revisor:", error);

    revisorDetail.renderError("No fue posible cargar el detalle del revisor.");
  }
};

const handleTableClick = (event) => {
  const button = event.target.closest('[data-action="view-detail"]');

  if (!button) return;

  const id = Number(button.dataset.revisorId);

  if (!Number.isInteger(id) || id <= 0) return;

  showRevisorDetail(id);
};

const bindEvents = () => {
  elements.search.addEventListener("input", renderRevisores);

  elements.cargaFilter.addEventListener("change", renderRevisores);

  elements.tableBody.addEventListener("click", handleTableClick);

  elements.retryButton.addEventListener("click", loadRevisores);
};

const initElements = () => {
  elements.search = document.querySelector("#revisorSearch");
  elements.cargaFilter = document.querySelector("#revisorCargaFilter");
  elements.tableBody = document.querySelector("#revisoresTableBody");
  elements.retryButton = document.querySelector("#retryRevisores");

  const modalElement = document.querySelector("#revisorDetailModal");

  elements.detailModal = bootstrap.Modal.getOrCreateInstance(modalElement);
};

const init = async () => {
  initElements();
  bindEvents();

  await loadRevisores();
};

export default {
  init,
};
