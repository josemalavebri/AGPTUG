import apiClient from "../infrastructure/apiClient.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const getAll = async () => {
  const response = await apiClient.get(API_ROUTES.rol.getAll);
  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.rol.getById(id));
  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.rol.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.rol.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.rol.delete(id));
};

export default {
  getAll,
  getById,
  create,
  update,
  delete: remove,
};
