
// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

export const initDom = (root) => {
  return {
    sortSelect: root.querySelector("#sortFilter"),
    pagination: root.querySelector("[data-pagination]"),
    app: root.querySelector('#app[data-page="areasConocimientoPage"]'),
    createButton: root.querySelector('button#createAreaButton'),
    searchInput: root.querySelector('input#areaSearchInput'),
    resetFiltersButton: root.querySelector('button#resetAreasFiltersButton'),
    tableBody: root.querySelector('tbody#areasTableBody'),
    rowTemplate: root.querySelector('template#areaRowTemplate'),
    emptyState: root.querySelector('#areasEmptyState'),
    form: root.querySelector('form#areaForm'),
    modalElement: root.querySelector('#areaFormModal'),
    modalTitle: root.querySelector('#areaFormModalTitle'),
    idInput: root.querySelector('input#areaId'),
    nombreInput: root.querySelector('input#areaNombre'),
    nombreFeedback: root.querySelector('#areaNombreFeedback'),
    descripcionInput: root.querySelector('textarea#areaDescripcion'),
    descripcionFeedback: root.querySelector('#areaDescripcionFeedback'),
    saveButton: root.querySelector('button#saveAreaButton'),
  };
};

export const initAreaRowDom = (template) => {
  const source = template.content.firstElementChild;
  const row = source.cloneNode(true);
  return {
    row,
    nombreElement: row.querySelector('[data-field="nombre"]'),
    descripcionElement: row.querySelector('[data-field="descripcion"]'),
    idElement: row.querySelector('[data-field="id"]'),
  };
};

// ======================================================
// LECTURA DE ACCIONES DEL DOM
// ======================================================

export const getAreaAction = (tableBody, event) => {
  const target = event.target;
  if (!target || typeof target.closest !== "function") return null;

  const button = target.closest("[data-action]");
  const row = button?.closest(".area-row");
  const id = Number(row?.dataset.areaId);
  if (!button || !tableBody.contains(button) || !id) return null;

  return { id, action: button.getAttribute("data-action") };
};

// ======================================================
// VALIDACIÓN DEL DOM
// ======================================================

export const validateDom = (dom) => {
  const hasElements = Object.values(dom).every((element) => element !== null);
  const row = dom.rowTemplate?.content.firstElementChild;

  return hasElements && Boolean(
    row?.matches('tr.area-row') &&
    row.querySelector('[data-field="nombre"]') &&
    row.querySelector('[data-field="descripcion"]') &&
    row.querySelector('[data-field="id"]'),
  );
};
