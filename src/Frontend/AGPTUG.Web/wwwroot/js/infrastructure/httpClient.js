import { TIMEOUT } from "../constants/config.js";
import errors from "./errors.js";

async function fetchWithTimeout(url, options = {}, timeout = TIMEOUT) {
  const controller = new AbortController();

  const timeoutId = setTimeout(() => {
    controller.abort();
  }, timeout);

  try {
    return await fetch(url, {
      ...options,
      signal: controller.signal,
    });
  } catch (error) {
    if (error?.name === "AbortError") {
      throw errors.createTimeoutError();
    }

    if (error instanceof TypeError) {
      throw errors.createNetworkError();
    }

    throw error;
  } finally {
    clearTimeout(timeoutId);
  }
}

async function handleResponse(response) {
  if (response.status === 204) {
    return null;
  }

  const contentType = response.headers.get("content-type");

  let data = null;

  if (contentType?.includes("application/json")) {
    try {
      data = await response.json();
    } catch {
      // La respuesta indicaba JSON,
      // pero el cuerpo no pudo ser interpretado.
    }
  }

  if (!response.ok) {
    throw errors.createBackendError(response.status, data);
  }

  return data;
}

async function execute(method, url, body = null, config = {}) {
  let finalUrl = url;

  if (config.params && Object.keys(config.params).length > 0) {
    const query = new URLSearchParams(config.params).toString();

    finalUrl += `?${query}`;
  }

  const options = {
    method,
    headers: {
      ...(config.headers || {}),
    },
  };

  if (body != null) {
    if (body instanceof FormData) {
      options.body = body;
    } else {
      options.body = JSON.stringify(body);

      if (!options.headers["Content-Type"]) {
        options.headers["Content-Type"] = "application/json";
      }
    }
  }

  const response = await fetchWithTimeout(finalUrl, options);

  return handleResponse(response);
}

function get(url, config) {
  return execute("GET", url, null, config);
}

function post(url, body, config) {
  return execute("POST", url, body, config);
}

function put(url, body, config) {
  return execute("PUT", url, body, config);
}

function remove(url, config) {
  return execute("DELETE", url, null, config);
}

export default {
  get,
  post,
  put,
  delete: remove,
};
