// Archivo: usuarioService.js
import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (query = { ordenFechaCreacion: "Desc" }) => {
  const response = await apiClient.getParams(API_ROUTES.usuario.getAll, query);

  return response.data;
};

const getRolesDisponibles = async () => {
  const response = await apiClient.get(API_ROUTES.usuario.getRolesDisponibles);
  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.usuario.getById(id));
  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.usuario.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.usuario.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.usuario.delete(id));
};

export default {
  getAll,
  getRolesDisponibles,
  getById,
  create,
  update,
  delete: remove,
};
