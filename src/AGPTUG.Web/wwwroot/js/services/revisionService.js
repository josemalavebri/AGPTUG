import apiClient from "../infrastructure/apiClient.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const getAllUsuarios = async () => {
  const response = await apiClient.get(API_ROUTES.revision.getAllUsuarios);

  return response.data;
};

export default {
  getAll: getAllUsuarios,
};
