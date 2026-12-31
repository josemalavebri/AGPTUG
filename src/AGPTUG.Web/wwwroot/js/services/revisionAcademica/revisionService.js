import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAllUsuarios = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.revision.getAllUsuarios, { orden: "Desc", ...params });

  return response.data;
};

const getDetailByAsignacion = async (asignacionId) => {
  const response = await apiClient.get(
    API_ROUTES.revision.getDetailByAsignacion(asignacionId),
  );

  return response.data;
};

const create = async (asignacionId, request) => {
  const response = await apiClient.post(
    API_ROUTES.revision.create(asignacionId),
    request,
  );

  return response.data;
};

const requestReviewerChange = async (asignacionId, request) => {
  const response = await apiClient.post(
    API_ROUTES.revision.requestReviewerChange(asignacionId),
    request,
  );

  return response.data;
};

const createVersion = async (propuestaId, request) => {
  const response = await apiClient.post(
    API_ROUTES.versionPropuesta.create(propuestaId),
    request,
  );

  return response.data;
};

export default {
  getAll: getAllUsuarios,
  getDetailByAsignacion,
  create,
  requestReviewerChange,
  createVersion,
};
