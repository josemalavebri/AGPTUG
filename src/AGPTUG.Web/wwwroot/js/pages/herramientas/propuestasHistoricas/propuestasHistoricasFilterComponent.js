const searchInput = document.getElementById("searchInput");
const pageSizeSelect = document.getElementById("pageSizeSelect");
const resetFiltersButton = document.getElementById("resetFiltersButton");

let debounceTimer = null;

const initEvents = ({ onSearch, onPageSizeChange, onReset }) => {
  searchInput.addEventListener("input", () => {
    clearTimeout(debounceTimer);

    debounceTimer = setTimeout(() => {
      onSearch(searchInput.value.trim());
    }, 350);
  });

  pageSizeSelect.addEventListener("change", () => {
    onPageSizeChange(Number(pageSizeSelect.value));
  });

  resetFiltersButton.addEventListener("click", () => {
    searchInput.value = "";
    pageSizeSelect.value = "10";

    onReset();
  });
};

const getSearch = () => searchInput.value.trim();

export default {
  initEvents,
  getSearch,
};
