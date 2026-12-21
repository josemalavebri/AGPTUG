import pilotoService from "../../../services/gestionAcademica/pilotoService.js";
import alertUI from "../../../components/ui/alert.js";

import pilotoFilter from "./pilotosFilterComponent.js";
import pilotoList from "./pilotosListComponent.js";
import pilotoDetail from "./pilotoDetailComponent.js";

import { MESSAGES } from "../../../constants/messages.js";

let pilotos = [];

const renderPilotos = () => {
  const filteredPilotos = pilotoFilter.filterPilotos(pilotos);

  pilotoList.renderPilotos(filteredPilotos);
};

const loadPilotos = async () => {
  pilotos = await pilotoService.getAll();

  renderPilotos();
};

const handleDetail = async (id) => {
  try {
    const piloto = await pilotoService.getDetail(id);
    pilotoDetail.open(piloto);
  } catch (error) {
    console.error(error);
    await alertUI.error("No fue posible cargar el detalle del piloto.");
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
    console.error(error);
    await alertUI.error("No fue posible cargar los pilotos.");
  }
};

export default {
  init,
};
