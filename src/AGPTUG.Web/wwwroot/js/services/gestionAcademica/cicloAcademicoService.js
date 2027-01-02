import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.cicloAcademico.getAll, { orden: "Desc", ...params });

  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.cicloAcademico.getById(id));

  return response.data;
};

const getVigente = async () => {
  const response = await apiClient.get(API_ROUTES.cicloAcademico.getVigente);
  return response.data;
};

const getEstados = async () => {
  const response = await apiClient.get(API_ROUTES.cicloAcademico.getEstados);

  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.cicloAcademico.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.cicloAcademico.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.cicloAcademico.delete(id));
};

export default {
  getAll,
  getById,
  getVigente,
  getEstados,
  create,
  update,
  delete: remove,
};
