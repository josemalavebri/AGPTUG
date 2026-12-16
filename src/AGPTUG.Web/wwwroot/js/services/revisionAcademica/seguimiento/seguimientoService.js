import apiClient from "../../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../../constants/apiRoutes.js";

const get = async () => {
  const response = await apiClient.get(API_ROUTES.seguimiento.get);

  return response.data;
};

export default {
  get,
};
