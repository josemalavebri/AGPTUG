import httpClient from "./httpClient.js";
import loader from "../components/ui/feedback/loader.js";
import { API_BASE_URL } from "../constants/config.js";
import errorMessage from "../utils/presentation/errorMessages.js";
import sessionExpired from "../components/ui/session/sessionExpired.js";
import { API_ROUTES } from "../constants/apiRoutes.js";

const buildUrl = (endpoint) => {
  return `${API_BASE_URL}${endpoint}`;
};

const normalizeError = (error) => {
  const details = error && typeof error === "object" ? error : {};
  return {
    ...details,
    cause: error,
    userMessage: errorMessage.getErrorMessage(error),
  };
};

const executeRequest = async (endpoint, request) => {
  loader.show();

  try {
    return await request();
  } catch (error) {
    const normalized = normalizeError(error);
    if (normalized.status === 401 && endpoint !== API_ROUTES.auth.login && globalThis.document?.getElementById("appShell")) {
      normalized.sessionExpired = true;
      void sessionExpired.show();
    }
    throw normalized;
  } finally {
    loader.hide();
  }
};

const get = (endpoint) => {
  return executeRequest(endpoint, () => httpClient.get(buildUrl(endpoint)));
};

const getParams = (endpoint, params = {}) => {
  return executeRequest(endpoint, () => httpClient.get(buildUrl(endpoint), { params }));
};

const post = (endpoint, body) => {
  return executeRequest(endpoint, () => httpClient.post(buildUrl(endpoint), body));
};

const put = (endpoint, body) => {
  return executeRequest(endpoint, () => httpClient.put(buildUrl(endpoint), body));
};

const remove = (endpoint) => {
  return executeRequest(endpoint, () => httpClient.delete(buildUrl(endpoint)));
};

export default {
  get,
  getParams,
  post,
  put,
  delete: remove,
};
