import emptyStateUI from "../../../components/ui/emptyState.js";

const perfilDocenteContainer = document.querySelector(
  "#perfilDocenteContainer",
);

const perfilDocenteTemplate = document.querySelector("#perfilDocenteTemplate");
const emptyStateContainer = document.querySelector("#emptyState");

const setContent = (container, selector, value) => {
  const element = container.querySelector(selector);

  if (element) {
    element.textContent = value ?? "";
  }
};

const createPerfilDocenteElement = (perfil) => {
  if (!perfilDocenteTemplate) return null;

  const clone = perfilDocenteTemplate.content.cloneNode(true);
  const perfilElement = clone.querySelector(".perfil-docente-item");

  if (!perfilElement) return null;

  perfilElement.dataset.perfilDocenteId = perfil.id;

  const nombreCompleto =
    `${perfil.nombres ?? ""} ${perfil.apellidos ?? ""}`.trim();

  setContent(clone, ".perfil-docente-name", nombreCompleto);
  setContent(clone, ".perfil-docente-cedula", perfil.cedula);

  setContent(
    clone,
    ".perfil-docente-titulo-tercer-nivel",
    perfil.tituloTercerNivel,
  );

  setContent(
    clone,
    ".perfil-docente-titulo-cuarto-nivel",
    perfil.tituloCuartoNivel || "No registrado",
  );

  setContent(clone, ".perfil-docente-tipo", perfil.tipoTrabajoTitulacion);

  return clone;
};

// ======================================================
// ESTADO VACÍO
// ======================================================

const renderEmptyState = () => {
  if (!emptyStateContainer) return;

  emptyStateContainer.replaceChildren(
    emptyStateUI.createEmptyState({
      icon: "bi-person-badge",
      title: "No se encontraron perfiles docentes",
      description: "No hay perfiles que coincidan con la búsqueda.",
    }),
  );

  emptyStateContainer.classList.remove("d-none");
};

// ======================================================
// RENDERIZAR
// ======================================================

const renderPerfilesDocentes = (perfiles = []) => {
  if (!perfilDocenteContainer || !Array.isArray(perfiles)) return;

  perfilDocenteContainer.replaceChildren();

  if (perfiles.length === 0) {
    renderEmptyState();
    return;
  }

  emptyStateContainer?.classList.add("d-none");

  const fragment = document.createDocumentFragment();

  perfiles.forEach((perfil) => {
    const element = createPerfilDocenteElement(perfil);

    if (element) {
      fragment.appendChild(element);
    }
  });

  perfilDocenteContainer.appendChild(fragment);
};

// ======================================================
// EVENTOS
// ======================================================

const initEvents = ({ onEdit, onDelete } = {}) => {
  if (!perfilDocenteContainer) return;

  perfilDocenteContainer.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action]");

    if (!button || !perfilDocenteContainer.contains(button)) return;

    const perfilElement = button.closest(".perfil-docente-item");

    if (!perfilElement) return;

    const perfilId = Number(perfilElement.dataset.perfilDocenteId);

    if (!Number.isInteger(perfilId) || perfilId <= 0) return;

    switch (button.dataset.action) {
      case "edit":
        onEdit?.(perfilId);
        break;

      case "delete":
        onDelete?.(perfilId);
        break;
    }
  });
};

export default {
  renderPerfilesDocentes,
  initEvents,
};
