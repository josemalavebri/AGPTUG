import propuestasHistoricasService from "../../../services/herramientas/propuestasHistoricas/propuestasHistoricasService.js";
import alertUI from "../../../components/ui/alert.js";

import filterComponent from "./propuestasHistoricasFilterComponent.js";
import listComponent from "./propuestasHistoricasListComponent.js";
import paginationComponent from "./propuestasHistoricasPaginationComponent.js";

import { MESSAGES } from "../../../constants/messages.js";

let currentPage = 1;
let pageSize = 10;
let search = "";

let requestId = 0;

const loadPropuestas = async () => {
  const currentRequest = ++requestId;

  try {
    listComponent.showLoading(true);

    const result = await propuestasHistoricasService.getAll({
      page: currentPage,
      pageSize,
      search,
    });

    // Evita que una respuesta anterior sobrescriba una búsqueda nueva.
    if (currentRequest !== requestId) return;

    listComponent.renderPropuestas(result.items);
    listComponent.renderCount(result.totalRecords);

    paginationComponent.renderPagination(result, handlePageChange);
  } catch (error) {
    if (currentRequest !== requestId) return;

    paginationComponent.clearPagination();

    listComponent.renderEmpty();
    listComponent.renderCount(0);

    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  } finally {
    if (currentRequest === requestId) {
      listComponent.showLoading(false);
    }
  }
};

const handleSearch = async (value) => {
  search = value;
  currentPage = 1;

  await loadPropuestas();
};

const handlePageSizeChange = async (value) => {
  pageSize = value;
  currentPage = 1;

  await loadPropuestas();
};

const handlePageChange = async (page) => {
  currentPage = page;

  await loadPropuestas();
};

const handleReset = async () => {
  search = "";
  currentPage = 1;
  pageSize = 10;

  await loadPropuestas();
};

const initEvents = () => {
  filterComponent.initEvents({
    onSearch: handleSearch,
    onPageSizeChange: handlePageSizeChange,
    onReset: handleReset,
  });
};

const init = async () => {
  try {
    initEvents();

    await loadPropuestas();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
