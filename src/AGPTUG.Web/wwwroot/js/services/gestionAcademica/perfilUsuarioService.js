import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getProfile = async () => {
  const response = await apiClient.get(API_ROUTES.perfilUsuario.getProfile);

  return response.data;
};

const updateProfile = async (request) => {
  await apiClient.put(API_ROUTES.perfilUsuario.updateProfile, request);
};

const updatePassword = async (request) => {
  await apiClient.put(API_ROUTES.perfilUsuario.updatePassword, request);
};

export default {
  getProfile,
  updateProfile,
  updatePassword,
};
