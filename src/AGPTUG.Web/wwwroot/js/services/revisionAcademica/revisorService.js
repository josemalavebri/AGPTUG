import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async (params = {}) => {
  const response = await apiClient.getParams(API_ROUTES.revisor.getAll, { orden: "Desc", ...params });
  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(API_ROUTES.revisor.getById(id));

  return response.data;
};

const getCandidatesForAssignment = async (propuestaId) => {
  const response = await apiClient.getParams(
    API_ROUTES.revisor.getCandidatesForAssignment,
    { propuestaId },
  );

  return response.data;
};

export default {
  getAll,
  getById,
  getCandidatesForAssignment,
};
