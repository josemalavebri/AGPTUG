import apiClient from "../../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../../constants/apiRoutes.js";

const getAll = async () => {
  const response = await apiClient.get(API_ROUTES.piloto.getAllCoordinacion);

  return response.data;
};

const getDetail = async (id) => {
  const response = await apiClient.get(
    API_ROUTES.piloto.getDetailCoordinacion(id),
  );

  return response.data;
};

export default {
  getAll,
  getDetail,
};
