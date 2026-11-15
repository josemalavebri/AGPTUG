import apiClient from "../infrastructure/apiClient.js";
import authStorage from "../auth/authStorage.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const login = async (credentials) => {
  const response = await apiClient.post(API_ROUTES.auth.login, credentials);

  authStorage.setUser(response.data);

  return response;
};

const logout = async () => {
  await apiClient.post(API_ROUTES.auth.logout);

  authStorage.removeUser();
};

export default {
  login,
  logout,
};
