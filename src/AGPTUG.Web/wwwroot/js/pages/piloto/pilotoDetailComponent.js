const modalElement = document.querySelector("#pilotoDetalleModal");

const subtitle = document.querySelector("#pilotoDetalleSubtitle");
const titulo = document.querySelector("#detalleTitulo");
const versionId = document.querySelector("#detalleVersionId");
const numeroVersion = document.querySelector("#detalleNumeroVersion");
const fechaCreacion = document.querySelector("#detalleFechaCreacion");
const cicloInicio = document.querySelector("#detalleCicloInicio");
const activo = document.querySelector("#detalleActivo");
const vigencia = document.querySelector("#detalleVigencia");

const ciclosContainer = document.querySelector("#ciclosVigenciaContainer");
const propuestasContainer = document.querySelector(
  "#propuestasRelacionadasContainer",
);
const propuestasCount = document.querySelector("#propuestasRelacionadasCount");
const propuestasEmpty = document.querySelector("#propuestasRelacionadasEmpty");

let modal = null;

const formatDate = (value) => {
  if (!value) return "—";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return "—";

  return new Intl.DateTimeFormat("es-EC", {
    day: "2-digit",
    month: "long",
    year: "numeric",
  }).format(date);
};

const setText = (element, value) => {
  if (element) element.textContent = value ?? "—";
};

const setBadge = (element, value, classes) => {
  if (!element) return;

  element.className = `badge ${classes[value] ?? "text-bg-secondary"}`;
  element.textContent = value;
};

const renderCiclos = (ciclos = []) => {
  ciclosContainer.replaceChildren();

  ciclos.forEach((ciclo, index) => {
    const column = document.createElement("div");
    column.className = "col-md-4";

    const card = document.createElement("div");
    card.className = "card h-100";

    const body = document.createElement("div");
    body.className = "card-body";

    const heading = document.createElement("div");
    heading.className =
      "d-flex justify-content-between align-items-center mb-2";

    const name = document.createElement("span");
    name.className = "fw-semibold";
    name.textContent = ciclo.nombre;

    const badge = document.createElement("span");
    badge.className = `badge ${
      ciclo.esCicloVigente ? "text-bg-primary" : "text-bg-light border"
    }`;
    badge.textContent = ciclo.esCicloVigente ? "Actual" : `Ciclo ${index + 1}`;

    const dates = document.createElement("p");
    dates.className = "small text-muted mb-0";
    dates.textContent = `${ciclo.fechaInicio} — ${ciclo.fechaFin}`;

    heading.append(name, badge);
    body.append(heading, dates);
    card.append(body);
    column.append(card);
    ciclosContainer.append(column);
  });
};

const renderPropuestas = (propuestas = []) => {
  propuestasContainer.replaceChildren();

  propuestasCount.textContent = `${propuestas.length} ${propuestas.length === 1 ? "propuesta" : "propuestas"}`;

  propuestasEmpty.classList.toggle("d-none", propuestas.length > 0);

  propuestas.forEach((propuesta) => {
    const row = document.createElement("tr");

    const values = [
      propuesta.titulo,
      propuesta.numeroVersion ? `Versión ${propuesta.numeroVersion}` : "—",
      propuesta.cicloAcademico,
      formatDate(propuesta.fechaRegistro),
    ];

    values.forEach((value, index) => {
      const cell = document.createElement("td");

      if (index === 0) cell.classList.add("ps-3");

      cell.textContent = value ?? "—";
      row.append(cell);
    });

    const statusCell = document.createElement("td");
    const status = document.createElement("span");

    status.className = `badge ${
      propuesta.activo ? "text-bg-success" : "text-bg-secondary"
    }`;
    status.textContent = propuesta.activo ? "Activa" : "Inactiva";

    statusCell.append(status);
    row.append(statusCell);

    propuestasContainer.append(row);
  });
};

const initializeModal = () => {
  if (!modalElement) return;

  if (!window.bootstrap?.Modal) {
    throw new Error("Bootstrap Modal no está disponible.");
  }

  modal = window.bootstrap.Modal.getOrCreateInstance(modalElement);
};

const renderDetail = (piloto) => {
  setText(subtitle, `Piloto #${piloto.id}`);
  setText(titulo, piloto.titulo);
  setText(versionId, piloto.versionPropuestaId);
  setText(numeroVersion, `Versión ${piloto.numeroVersion}`);
  setText(fechaCreacion, formatDate(piloto.fechaCreacion));
  setText(cicloInicio, piloto.cicloInicio);

  setBadge(activo, piloto.activo ? "Activo" : "Inactivo", {
    Activo: "text-bg-success",
    Inactivo: "text-bg-secondary",
  });

  setBadge(vigencia, piloto.estadoVigencia, {
    Vigente: "text-bg-success",
    "Por vencer": "text-bg-warning",
    Vencido: "text-bg-danger",
  });

  renderCiclos(piloto.ciclosVigencia ?? []);
  renderPropuestas(piloto.propuestasRelacionadas ?? []);
};

const open = (piloto) => {
  renderDetail(piloto);
  modal?.show();
};

export default {
  initializeModal,
  open,
};
