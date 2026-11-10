import httpClient from "./httpClient.js";
import loader from "../components/ui/loader.js";
import { API_BASE_URL } from "../constants/config.js";
import errorMessage from "../utils/errorMessages.js";
import authStorage from "../auth/authStorage.js";

const buildUrl = (endpoint) => {
  return `${API_BASE_URL}${endpoint}`;
};

const getConfig = () => {
  return {
    headers: authStorage.getAuthorizationHeader(),
  };
};

const processResponse = (response) => {
  if (response?.token) {
    authStorage.setSession(response.data, response.token);
  }

  return response;
};

const executeRequest = async (request) => {
  loader.show();

  try {
    const response = await request();

    return processResponse(response);
  } catch (error) {
    error.userMessage = errorMessage.getErrorMessage(error);

    throw error;
  } finally {
    loader.hide();
  }
};

const get = (endpoint) => {
  return executeRequest(() => httpClient.get(buildUrl(endpoint), getConfig()));
};

const getParams = (endpoint, params = {}) => {
  return executeRequest(() =>
    httpClient.get(buildUrl(endpoint), {
      ...getConfig(),
      params,
    }),
  );
};

const post = (endpoint, body) => {
  return executeRequest(() =>
    httpClient.post(buildUrl(endpoint), body, getConfig()),
  );
};

const put = (endpoint, body) => {
  return executeRequest(() =>
    httpClient.put(buildUrl(endpoint), body, getConfig()),
  );
};

const remove = (endpoint) => {
  return executeRequest(() =>
    httpClient.delete(buildUrl(endpoint), getConfig()),
  );
};

export default {
  get,
  getParams,
  post,
  put,
  delete: remove,
};
