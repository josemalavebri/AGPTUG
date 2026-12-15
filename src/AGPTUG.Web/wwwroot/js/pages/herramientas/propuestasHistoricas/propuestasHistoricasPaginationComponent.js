const container = document.getElementById("paginationContainer");
const paginationInfo = document.getElementById("paginationInfo");

const renderPagination = (result, onPageChange) => {
  const {
    page,
    totalPages,
    totalRecords,
    pageSize,
    hasPreviousPage,
    hasNextPage,
  } = result;

  const start = totalRecords === 0 ? 0 : (page - 1) * pageSize + 1;

  const end = Math.min(page * pageSize, totalRecords);

  paginationInfo.textContent = `Mostrando ${start} - ${end} de ${totalRecords} registros`;

  container.innerHTML = "";

  if (totalPages <= 1) return;

  const createButton = (label, targetPage, disabled, active = false) => {
    const item = document.createElement("li");

    item.className = `page-item ${disabled ? "disabled" : ""} ${active ? "active" : ""}`;

    const button = document.createElement("button");

    button.type = "button";
    button.className = "page-link";
    button.textContent = label;
    button.disabled = disabled;

    button.addEventListener("click", () => {
      onPageChange(targetPage);
    });

    item.appendChild(button);

    return item;
  };

  container.appendChild(createButton("Anterior", page - 1, !hasPreviousPage));

  const startPage = Math.max(1, page - 2);
  const endPage = Math.min(totalPages, page + 2);

  if (startPage > 1) {
    container.appendChild(createButton("1", 1, false, page === 1));

    if (startPage > 2) {
      const dots = document.createElement("li");
      dots.className = "page-item disabled";
      dots.innerHTML = '<span class="page-link">...</span>';
      container.appendChild(dots);
    }
  }

  for (let current = startPage; current <= endPage; current++) {
    container.appendChild(
      createButton(String(current), current, false, current === page),
    );
  }

  if (endPage < totalPages) {
    if (endPage < totalPages - 1) {
      const dots = document.createElement("li");
      dots.className = "page-item disabled";
      dots.innerHTML = '<span class="page-link">...</span>';
      container.appendChild(dots);
    }

    container.appendChild(
      createButton(String(totalPages), totalPages, false, page === totalPages),
    );
  }

  container.appendChild(createButton("Siguiente", page + 1, !hasNextPage));
};

const clearPagination = () => {
  container.innerHTML = "";
  paginationInfo.textContent = "Mostrando 0 registros";
};

export default {
  renderPagination,
  clearPagination,
};
