// ======================================================
// IMPORTACIONES
// ======================================================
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
  return Boolean(dom && dom.sectionTemplate && dom.rowTemplate) &&
    Boolean(dom.sectionTemplate?.content?.firstElementChild) &&
    Boolean(dom.rowTemplate?.content?.firstElementChild);
};
// ======================================================
// RENDERIZADO
// ======================================================

const renderSublineas = (context, host, linea, sublineas = []) => {
  if (!host || !context.dom.sectionTemplate || !context.dom.rowTemplate)
    return;
  const section = context.dom.sectionTemplate.content.firstElementChild.cloneNode(true);
  section.querySelector('[data-field="lineaNombre"]').textContent =
    linea.nombre;
  const tableBody = section.querySelector(".sublineas-table-body");
  const emptyState = section.querySelector(".sublineas-empty-state");
  if (sublineas.length === 0) {
    tableBody.closest("table").classList.add("d-none");
    emptyState.replaceChildren(context.dependencies.emptyStateUI.createEmptyState({
      icon: "bi-diagram-3",
      title: "Sin sublíneas",
      description: "Agrega la primera sublínea para esta línea."
    }));
    emptyState.classList.remove("d-none");
  }
  else {
    emptyState.classList.add("d-none");
    sublineas.forEach((sublinea) => {
      const row = context.dom.rowTemplate.content.firstElementChild.cloneNode(true);
      row.dataset.sublineaId = sublinea.id;
      row.querySelector("[data-field=\"nombre\"]").textContent = sublinea.nombre;
      row.querySelector("[data-field=\"descripcion\"]").textContent = sublinea.descripcion || "—";
      tableBody.appendChild(row);
    });
  }
  host.replaceChildren(section);
};
// ======================================================
// INICIALIZACIÓN DEL MÓDULO
// ======================================================

const init = (dom, dependencies, onError) => {
  if (!validateDom(dom)) {
    return null;
  }
  if (typeof onError !== "function") {
    return null;
  }
  const context = createContext(dom, dependencies, onError);
  return context;
};

export default { init, renderSublineas, validateDom };
