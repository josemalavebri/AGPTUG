import apiClient from "../../infrastructure/apiClient.js";
import { API_ROUTES } from "../../constants/apiRoutes.js";

const getAll = async ({ page = 1, pageSize = 10, search = "", orden = "Desc" }) => {
  const response = await apiClient.getParams(
    API_ROUTES.propuestasHistoricas.getAll,
    {
      page,
      pageSize,
      search,
      orden,
    },
  );

  return response.data;
};

const getById = async (id) => {
  const response = await apiClient.get(
    API_ROUTES.propuestasHistoricas.getById(id),
  );

  return response.data;
};

export default {
  getAll,
  getById,
};
