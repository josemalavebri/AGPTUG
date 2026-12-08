const participantesContainer = document.querySelector(
  "#participantesContainer",
);

const createParticipantRow = (participante, index) => {
  const row = document.createElement("tr");

  const numberCell = document.createElement("td");
  numberCell.textContent = index + 1;
  numberCell.className = "text-center";

  const nameCell = document.createElement("td");
  nameCell.textContent = `${participante.nombres} ${participante.apellidos}`;

  const identificationCell = document.createElement("td");
  identificationCell.textContent = participante.cedula || "Sin identificación";

  row.append(numberCell, nameCell, identificationCell);

  return row;
};

const render = (participantes = []) => {
  if (!participantesContainer) return;

  participantesContainer.replaceChildren();

  if (!participantes.length) {
    const row = document.createElement("tr");
    const cell = document.createElement("td");

    cell.colSpan = 3;
    cell.className = "text-center text-muted py-4";
    cell.textContent = "No hay participantes registrados.";

    row.appendChild(cell);
    participantesContainer.appendChild(row);

    return;
  }

  const fragment = document.createDocumentFragment();

  participantes.forEach((participante, index) => {
    fragment.appendChild(createParticipantRow(participante, index));
  });

  participantesContainer.appendChild(fragment);
};

export default { render };
