import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";
import areasConocimientoService from "../gestionInvestigacion/areasConocimientoService.js";

const getAll = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.perfilDocente.getAll, { orden: "Desc", ...params });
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

const reactivar = async (personaId) => {
  await apiClient.put(API_ROUTES.perfilDocente.reactivar(personaId));
};

const update = async (id, request) => {
  await apiClient.put(API_ROUTES.perfilDocente.update(id), request);
};

const remove = async (id) => {
  await apiClient.delete(API_ROUTES.perfilDocente.delete(id));
};

// ======================================================
// CATÁLOGOS
// ======================================================

const getTiposTrabajoTitulacion = async () => {
  const response = await apiClient.get(API_ROUTES.perfilDocente.getTiposTrabajoTitulacion);
  return response.data;
};

const getAreasConocimiento = async () => areasConocimientoService.getAll();

export default {
  getAll,
  getById,
  getPersonasDisponibles,
  getTiposTrabajoTitulacion,
  getAreasConocimiento,
  create,
  reactivar,
  update,
  delete: remove,
};
