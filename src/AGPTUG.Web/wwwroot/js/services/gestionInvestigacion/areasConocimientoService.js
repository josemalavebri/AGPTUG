import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.areaConocimiento.getAll, { orden: "Desc", ...params });
  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(
    API_ROUTES.areaConocimiento.getById(id),
  );
  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.areaConocimiento.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.areaConocimiento.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.areaConocimiento.delete(id));
};

export default {
  getAll,
  getById,
  create,
  update,
  delete: remove,
};
