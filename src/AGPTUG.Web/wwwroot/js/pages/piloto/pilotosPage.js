import pilotoService from "../../services/pilotoService.js";
import alertUI from "../../components/ui/alert.js";

import pilotoFilter from "./pilotoFilterComponent.js";
import pilotoList from "./pilotoListComponent.js";
import pilotoDetail from "./pilotoDetailComponent.js";

import { MESSAGES } from "../../constants/messages.js";

const totalPilotos = document.querySelector("#totalPilotos");
const pilotosVigentes = document.querySelector("#pilotosVigentes");
const pilotosPorVencer = document.querySelector("#pilotosPorVencer");
const pilotosVencidos = document.querySelector("#pilotosVencidos");

let pilotos = [];

const renderSummary = () => {
  if (totalPilotos) {
    totalPilotos.textContent = pilotos.length;
  }

  if (pilotosVigentes) {
    pilotosVigentes.textContent = pilotos.filter(
      (p) => p.estadoVigencia === "Vigente",
    ).length;
  }

  if (pilotosPorVencer) {
    pilotosPorVencer.textContent = pilotos.filter(
      (p) => p.estadoVigencia === "Por vencer",
    ).length;
  }

  if (pilotosVencidos) {
    pilotosVencidos.textContent = pilotos.filter(
      (p) => p.estadoVigencia === "Vencido",
    ).length;
  }
};

const renderPilotos = () => {
  const filteredPilotos = pilotoFilter.filterPilotos(pilotos);

  pilotoList.renderPilotos(filteredPilotos);
};

const loadPilotos = async () => {
  pilotos = await pilotoService.getAllCoordinacion();

  renderSummary();
  renderPilotos();
};

const handleDetail = async (id) => {
  try {
    const piloto = await pilotoService.getDetailCoordinacion(id);

    pilotoDetail.open(piloto);
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

const initEvents = () => {
  pilotoFilter.initEvents(renderPilotos);

  pilotoList.initEvents({
    onDetail: handleDetail,
  });

  pilotoDetail.initializeModal();
};

const init = async () => {
  try {
    initEvents();

    await loadPilotos();
  } catch (error) {
    await alertUI.error(error.userMessage ?? MESSAGES.ERROR.GENERIC);
  }
};

export default {
  init,
};
