const DEFAULT_OPTIONS = {
  containerSelector: ".pagination-container",
  emptyMessage: "No se encontraron registros",
  itemName: "registros",
};

const createPagination = (options = {}) => {
  const config = { ...DEFAULT_OPTIONS, ...options };

  let currentPage = 1;
  let pageSize = 0;
  let totalRecords = 0;
  let isLoaded = false;
  let onPageChangeCallback = null;

  const getContainer = () => document.querySelector(config.containerSelector);

  const getTotalPages = () => {
    if (!pageSize) return 1;
    return Math.max(1, Math.ceil(totalRecords / pageSize));
  };

  const getStart = () => (currentPage - 1) * pageSize;

  const changePage = (page) => {
    const totalPages = getTotalPages();
    if (page < 1 || page > totalPages || page === currentPage) return;

    currentPage = page;
    render();
    onPageChangeCallback?.();
  };

  const createPageItem = (page) => {
    const item = document.createElement("li");
    item.className = "page-item";
    if (page === currentPage) item.classList.add("active");

    const button = document.createElement("button");
    button.type = "button";
    button.className = "page-link";
    button.textContent = page;
    button.addEventListener("click", () => changePage(page));

    item.appendChild(button);
    return item;
  };

  const createNavigationItem = (direction) => {
    const item = document.createElement("li");
    const isPrevious = direction === "previous";
    const totalPages = getTotalPages();
    const disabled = isPrevious
      ? currentPage === 1
      : currentPage === totalPages;

    item.className = "page-item";
    if (disabled) item.classList.add("disabled");

    const button = document.createElement("button");
    button.type = "button";
    button.className = "page-link";
    button.setAttribute("aria-label", isPrevious ? "Anterior" : "Siguiente");
    button.innerHTML = isPrevious
      ? '<i class="bi bi-chevron-left"></i>'
      : '<i class="bi bi-chevron-right"></i>';

    if (!disabled) {
      const nextPage = isPrevious ? currentPage - 1 : currentPage + 1;
      button.addEventListener("click", () => changePage(nextPage));
    }

    item.appendChild(button);
    return item;
  };

  const renderSummary = (container) => {
    const summary = container.querySelector(".pagination-summary");
    if (!summary) return;

    if (!isLoaded || totalRecords === 0) {
      summary.textContent = config.emptyMessage;
      return;
    }

    const start = getStart() + 1;
    const end = Math.min(getStart() + pageSize, totalRecords);
    summary.textContent = `Mostrando ${start}–${end} de ${totalRecords} ${config.itemName}`;
  };

  const renderPages = (container) => {
    const pagination = container.querySelector(".pagination");
    if (!pagination) return;

    pagination.innerHTML = "";
    if (!isLoaded || !pageSize) return;

    const totalPages = getTotalPages();
    pagination.appendChild(createNavigationItem("previous"));

    for (let page = 1; page <= totalPages; page++) {
      pagination.appendChild(createPageItem(page));
    }

    pagination.appendChild(createNavigationItem("next"));
  };

  const render = () => {
    const container = getContainer();
    if (!container) return;

    renderSummary(container);
    renderPages(container);
  };

  const setPagination = (paginationData) => {
    if (!paginationData) return;

    pageSize = Number(paginationData.pageSize) || 0;
    currentPage = Number(paginationData.pageNumber) || 1;
    totalRecords = Number(paginationData.totalRecordsFiltered) || 0;
    isLoaded = true;

    render();
  };

  const reset = () => {
    currentPage = 1;
    render();
  };

  const init = () => {
    currentPage = 1;
    pageSize = 0;
    totalRecords = 0;
    isLoaded = false;
    render();
  };

  const getParams = () => {
    if (!isLoaded) return null;
    return {
      start: getStart(),
      length: pageSize,
    };
  };

  const onPageChange = (callback) => {
    onPageChangeCallback = callback;
  };

  return {
    init,
    render,
    reset,
    setPagination,
    getParams,
    onPageChange,
  };
};

export default createPagination;
