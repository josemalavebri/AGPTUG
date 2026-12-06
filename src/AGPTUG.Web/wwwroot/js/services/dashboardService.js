import apiClient from "../infrastructure/apiClient.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const getDashboard = async () => {
  const response = await apiClient.get(API_ROUTES.dashboard.getDashboard);

  return response.data;
};

export default {
  getDashboard,
};
