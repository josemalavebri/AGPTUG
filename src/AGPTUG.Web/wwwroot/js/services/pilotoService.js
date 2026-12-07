import apiClient from "../infrastructure/apiClient.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const getAllCoordinacion = async () => {
  const response = await apiClient.get(API_ROUTES.piloto.getAllCoordinacion);

  return response.data;
};

const getDetailCoordinacion = async (id) => {
  const response = await apiClient.get(
    API_ROUTES.piloto.getDetailCoordinacion(id),
  );

  return response.data;
};

export default {
  getAllCoordinacion,
  getDetailCoordinacion,
};
