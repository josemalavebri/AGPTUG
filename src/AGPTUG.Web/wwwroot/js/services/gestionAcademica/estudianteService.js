import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (filtros = {}) => {
  const response = await apiClient.getParams(
    API_ROUTES.estudiante.getAll,
    { orden: "Desc", ...filtros },
  );

  return response.data;
};

const getParaSelector = async (buscar = "") => {
  const response = await apiClient.getParams(
    API_ROUTES.estudiante.getParaSelector,
    { buscar },
  );

  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.estudiante.getById(id));

  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.estudiante.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.estudiante.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.estudiante.delete(id));
};

export default {
  getAll,
  getParaSelector,
  getById,
  create,
  update,
  delete: remove,
};
