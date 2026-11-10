import apiClient from "../infrastructure/apiClient.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const login = async (data) => {
  return await apiClient.post(API_ROUTES.auth.login, data);
};
const logout = async () => {
  return await apiClient.post(API_ROUTES.auth.logout);
};

export default {
  login,
  logout,
};
