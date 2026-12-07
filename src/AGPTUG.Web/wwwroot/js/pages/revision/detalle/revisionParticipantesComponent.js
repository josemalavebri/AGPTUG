const participantesContainer = document.querySelector(
  "#participantesContainer",
);

const createParticipantCard = (participante) => {
  const column = document.createElement("div");
  column.className = "col-md-6";

  const card = document.createElement("div");
  card.className = "border rounded-3 p-3 h-100";

  const name = document.createElement("h6");
  name.className = "fw-semibold mb-2";
  name.textContent = `${participante.nombres} ${participante.apellidos}`;

  const identification = document.createElement("p");
  identification.className = "small text-muted mb-1";
  identification.textContent = `Cédula: ${participante.cedula}`;

  const email = document.createElement("p");
  email.className = "small text-muted mb-0";
  email.textContent = participante.correo || "Sin correo registrado";

  card.append(name, identification, email);
  column.appendChild(card);

  return column;
};

const render = (participantes = []) => {
  participantesContainer.replaceChildren();

  if (!participantes.length) {
    const message = document.createElement("div");
    message.className = "col-12 text-muted small";
    message.textContent = "No hay participantes registrados.";

    participantesContainer.appendChild(message);
    return;
  }

  const fragment = document.createDocumentFragment();

  participantes.forEach((participante) => {
    fragment.appendChild(createParticipantCard(participante));
  });

  participantesContainer.appendChild(fragment);
};

export default { render };
