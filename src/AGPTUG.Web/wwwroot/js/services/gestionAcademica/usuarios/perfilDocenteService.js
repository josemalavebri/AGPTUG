import apiClient from "../../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../../constants/apiRoutes.js";

const getAll = async () => {
  const response = await apiClient.get(API_ROUTES.perfilDocente.getAll);
  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.perfilDocente.getById(id));
  return response.data;
};

const getPersonasDisponibles = async () => {
  const response = await apiClient.get(
    API_ROUTES.perfilDocente.getPersonasDisponibles,
  );

  return response.data;
};

const create = async (request) => {
  await apiClient.post(API_ROUTES.perfilDocente.create, request);
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.perfilDocente.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.perfilDocente.delete(id));
};

// ======================================================
// CATÁLOGOS TEMPORALES
// ======================================================

const getTiposTrabajoTitulacion = async () => [
  { id: 1, nombre: "Desarrollo" },
  { id: 2, nombre: "Investigación" },
];

const getAreasConocimiento = async () => [
  { id: 1, nombre: "Desarrollo de software" },
  { id: 2, nombre: "Inteligencia artificial" },
  { id: 3, nombre: "Bases de datos" },
  { id: 4, nombre: "Redes y telecomunicaciones" },
  { id: 5, nombre: "Ingeniería de software" },
  { id: 6, nombre: "Seguridad informática" },
];

export default {
  getAll,
  getById,
  getPersonasDisponibles,
  getTiposTrabajoTitulacion,
  getAreasConocimiento,
  create,
  update,
  delete: remove,
};
