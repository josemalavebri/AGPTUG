import pagination from "./pagination.js";
import errors from "../../infrastructure/errors.js";

const footers = new WeakMap();

const renderPage = (context, page) => {
  const { items, renderRows, size } = context;
  const pageSize = Number(size.value);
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

const init = (owner, footer) => {
  const size = footer.querySelector("[data-pagination-size]");
  const dom = {
    container: footer.querySelector("[data-pagination-list]"),
    paginationInfo: footer.querySelector("[data-pagination-summary]"),
    navigation: footer.querySelector("[data-pagination-nav]")
  };
  const onError = owner.onError ?? owner.dependencies.handleError;
  const component = pagination.init(dom, owner.dependencies, onError);
  if (!size || !component)
    throw errors.createClientError(new Error("El pie de paginación está incompleto."));
  const context = { pagination: component, size, page: 1 };
  size.value = "10";
  size.addEventListener("change", () => {
    try {
      renderPage(context, 1);
    }
    catch (error) {
      return onError(errors.normalizeClientError(error));
    }
  });
  footers.set(footer, context);
  return context;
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
