import pagination from "./pagination.js";
import errors from "../../infrastructure/errors.js";

const footers = new WeakMap();

const renderPage = (context, page) => {
  const { items, renderRows, dom } = context;
  const pageSize = Number(dom.size.value);
  const totalRecords = items.length;
  const totalPages = Math.ceil(totalRecords / pageSize);
  context.page = Math.max(1, Math.min(page, totalPages));
  const start = (context.page - 1) * pageSize;
  renderRows(items.slice(start, start + pageSize), start);
  pagination.renderPagination(context.pagination, {
    page: context.page,
    pageSize,
    totalRecords,
    totalPages,
    hasPreviousPage: context.page > 1,
    hasNextPage: context.page < totalPages
  }, renderPage.bind(null, context));
};

const initFooterDom = (footer) => {
  return {
    size: footer.querySelector("[data-pagination-size]"),
    container: footer.querySelector("[data-pagination-list]"),
    paginationInfo: footer.querySelector("[data-pagination-summary]"),
    navigation: footer.querySelector("[data-pagination-nav]")
  };
};

const init = (owner, footer) => {
  const dom = initFooterDom(footer);
  if (!dom.size || !pagination.validateDom(dom)) {
    throw errors.createClientError(new Error("El pie de paginación está incompleto."));
  }

  const onError = owner.onError ?? owner.dependencies.handleError;
  const component = pagination.init(dom, owner.dependencies, onError);
  if (!component) {
    throw errors.createClientError(new Error("El pie de paginación está incompleto."));
  }

  const context = { dom, pagination: component, onError, page: 1 };
  dom.size.value = "10";
  initEvent(context);
  footers.set(footer, context);
  return context;
};

const initEvent = (context) => {
  context.dom.size.addEventListener("change", handleSizeChange.bind(null, context));
};

const handleSizeChange = async (context) => {
  try {
    renderPage(context, 1);
  } catch (error) {
    const result = await context.onError(errors.createClientError(error));
    return result;
  }
};

const render = (owner, items, renderRows, {
  selector = "[data-pagination]",
  reset = true
} = {}) => {
  const footer = owner.dependencies.root.querySelector(selector);
  if (!footer)
    throw errors.createClientError(new Error("No se encontró el pie de paginación."));
  const context = footers.get(footer) ?? init(owner, footer);
  context.items = items;
  context.renderRows = renderRows;
  renderPage(context, reset ? 1 : context.page);
};

export default { render };
