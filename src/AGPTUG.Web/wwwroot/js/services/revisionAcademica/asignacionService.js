import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.asignacion.getAll, { orden: "Desc", ...params });
  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.asignacion.getById(id));

  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.asignacion.create, request);
};

export default {
  getAll,
  getById,
  create,
};
