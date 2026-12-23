import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async () => {
  const response = await apiClient.get(
    API_ROUTES.sublineaInvestigacion.getAll,
  );
  return response.data;
};

const getByLineaId = async (lineaId) => {
  const response = await apiClient.get(
    API_ROUTES.lineaInvestigacion.getById(lineaId),
  );
  return response.data.sublineas;
};

const getById = async (id) => {
  const response = await apiClient.get(
    API_ROUTES.sublineaInvestigacion.getById(id),
  );
  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.sublineaInvestigacion.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.sublineaInvestigacion.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.sublineaInvestigacion.delete(id));
};

export default {
  getAll,
  getByLineaId,
  getById,
  create,
  update,
  delete: remove,
};
