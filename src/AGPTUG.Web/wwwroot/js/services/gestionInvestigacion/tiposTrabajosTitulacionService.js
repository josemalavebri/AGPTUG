import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async () => {
  const response = await apiClient.get(API_ROUTES.tipoTrabajoTitulacion.getAll);
  return response.data;
};

export default {
  getAll,
};
