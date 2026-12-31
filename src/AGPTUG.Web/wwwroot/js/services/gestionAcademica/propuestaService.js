import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.propuesta.getAll, { orden: "Desc", ...params });
  return response.data;
};

async function getById(id) {
  const response = await apiClient.get(API_ROUTES.propuesta.getById(id));

  return response.data;
}

const create = async (request) => {
  await apiClient.post(API_ROUTES.propuesta.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.propuesta.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.propuesta.delete(id));
};

export default {
  getAll,
  getById,
  create,
  update,
  delete: remove,
};
