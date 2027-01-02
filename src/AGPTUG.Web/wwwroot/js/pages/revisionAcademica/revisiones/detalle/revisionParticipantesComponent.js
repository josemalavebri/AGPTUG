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
  return Boolean(dom && dom.participantesContainer);
};
// ======================================================
// RENDERIZADO
// ======================================================

const render = (context, participantes = []) => {
  if (!context.dom.participantesContainer)
    return;
  context.dom.participantesContainer.replaceChildren();
  if (!participantes.length) {
    const row = context.dependencies.root.createElement("tr");
    const cell = context.dependencies.root.createElement("td");
    cell.colSpan = 3;
    cell.className = "text-center text-muted py-4";
    cell.textContent = "No hay participantes registrados.";
    row.appendChild(cell);
    context.dom.participantesContainer.appendChild(row);
    return;
  }
  const fragment = context.dependencies.root.createDocumentFragment();
  participantes.forEach((participante, index) => {
    fragment.appendChild(createParticipantRow(context, participante, index));
  });
  context.dom.participantesContainer.appendChild(fragment);
};
// ======================================================
// ACCIONES Y MANEJADORES
// ======================================================

const createParticipantRow = (context, participante, index) => {
  const row = context.dependencies.root.createElement("tr");
  const numberCell = context.dependencies.root.createElement("td");
  numberCell.textContent = index + 1;
  numberCell.className = "text-center";
  const nameCell = context.dependencies.root.createElement("td");
  nameCell.textContent = `${participante.nombres} ${participante.apellidos}`;
  const identificationCell = context.dependencies.root.createElement("td");
  identificationCell.textContent = participante.cedula || "Sin identificación";
  row.append(numberCell, nameCell, identificationCell);
  return row;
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

export default { init, render, validateDom };
