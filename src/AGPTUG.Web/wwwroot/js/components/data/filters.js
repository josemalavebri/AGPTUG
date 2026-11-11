import debounce from "../../utils/debounce.js";

const searchInput = document.querySelector("#searchInput");
const statusFilter = document.querySelector("#statusFilter");
const priorityFilter = document.querySelector("#priorityFilter");
const categoryFilter = document.querySelector("#categoryFilter");
const resetFiltersButton = document.querySelector("#resetFiltersButton");

const getFilters = () => {
  const filters = {};
  const search = searchInput?.value.trim();

  if (search) filters.Busqueda = search;
  if (statusFilter?.value) filters.IdEstado = Number(statusFilter.value);
  if (priorityFilter?.value) filters.IdPrioridad = Number(priorityFilter.value);
  if (categoryFilter?.value) filters.IdCategoria = Number(categoryFilter.value);

  return Object.keys(filters).length > 0 ? filters : null;
};

const renderCategories = (categories = []) => {
  if (!categoryFilter) return;

  categoryFilter.innerHTML = '<option value="">Todas las categorías</option>';

  categories.forEach((category) => {
    const option = document.createElement("option");
    option.value = category.idCategoria;
    option.textContent = category.nombre;
    categoryFilter.appendChild(option);
  });
};

const reset = (onFilter) => {
  if (searchInput) searchInput.value = "";
  if (statusFilter) statusFilter.value = "";
  if (priorityFilter) priorityFilter.value = "";
  if (categoryFilter) categoryFilter.value = "";

  onFilter();
};

const initEvents = (onFilter) => {
  const debouncedFilter = debounce(onFilter, 500);

  searchInput?.addEventListener("input", debouncedFilter);
  statusFilter?.addEventListener("change", onFilter);
  priorityFilter?.addEventListener("change", onFilter);
  categoryFilter?.addEventListener("change", onFilter);
  resetFiltersButton?.addEventListener("click", () => reset(onFilter));
};

export default {
  getFilters,
  renderCategories,
  initEvents,
};
