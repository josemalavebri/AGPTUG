import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getDashboardAcademico = async () => {
  const response = await apiClient.get(
    API_ROUTES.dashboardAcademico.getDashboardAcademico,
  );

  return response.data;
};

export default {
  getDashboardAcademico,
};
