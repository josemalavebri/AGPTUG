// ======================================================
// IMPORTACIONES
// ======================================================

import errors from "../../../infrastructure/errors.js";
// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const createContext = (dom, dependencies, onError) => {
  return { dom, dependencies, onError, state: {}, components: {} };
};
// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

const validateDom = (dom) => {
  return Boolean(dom && dom.container && dom.paginationInfo);
};
// ======================================================
// HELPERS INTERNOS
// ======================================================

const clearPagination = (context) => {
  context.dom.container.innerHTML = "";
  context.dom.paginationInfo.textContent = "Mostrando 0 registros";
  return true;
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderPagination = (context, result, onPageChange) => {
  const { page, totalPages, totalRecords, pageSize, hasPreviousPage, hasNextPage, } = result;
  const start = totalRecords === 0 ? 0 : (page - 1) * pageSize + 1;
  const end = Math.min(page * pageSize, totalRecords);
  context.dom.paginationInfo.textContent = `Mostrando ${start} - ${end} de ${totalRecords} registros`;
  context.dom.container.innerHTML = "";
  if (totalPages <= 1)
    return;
  const createButton = (label, targetPage, disabled, active = false) => {
    const item = context.dependencies.root.createElement("li");
    item.className = `page-item ${disabled ? "disabled" : ""} ${active ? "active" : ""}`;
    const button = context.dependencies.root.createElement("button");
    button.type = "button";
    button.className = "page-link";
    button.textContent = label;
    button.disabled = disabled;
    initPageChangeEvent(context, button, onPageChange, targetPage);
    item.appendChild(button);
    return item;
  };
  context.dom.container.appendChild(createButton("Anterior", page - 1, !hasPreviousPage));
  const startPage = Math.max(1, page - 2);
  const endPage = Math.min(totalPages, page + 2);
  if (startPage > 1) {
    context.dom.container.appendChild(createButton("1", 1, false, page === 1));
    if (startPage > 2) {
      const dots = context.dependencies.root.createElement("li");
      dots.className = "page-item disabled";
      dots.innerHTML = "<span class=\"page-link\">...</span>";
      context.dom.container.appendChild(dots);
    }
  }
  for (let current = startPage; current <= endPage; current++) {
    context.dom.container.appendChild(createButton(String(current), current, false, current === page));
  }
  if (endPage < totalPages) {
    if (endPage < totalPages - 1) {
      const dots = context.dependencies.root.createElement("li");
      dots.className = "page-item disabled";
      dots.innerHTML = "<span class=\"page-link\">...</span>";
      context.dom.container.appendChild(dots);
    }
    context.dom.container.appendChild(createButton(String(totalPages), totalPages, false, page === totalPages));
  }
  context.dom.container.appendChild(createButton("Siguiente", page + 1, !hasNextPage));
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const handlePageChange = async (context, onPageChange, targetPage) => {
  try {
    return await onPageChange(targetPage);
  }
  catch (error) {
    return context.onError(error?.code || error?.status ? error : errors.createClientError(error));
  }
};
// ======================================================
// REGISTRO DE EVENTOS
// ======================================================

const initPageChangeEvent = (context, button, onPageChange, targetPage) => {
  button.addEventListener("click", handlePageChange.bind(null, context, onPageChange, targetPage));
  return true;
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom))
    return null;
  if (typeof onError !== "function")
    return null;
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, renderPagination, clearPagination, validateDom };
