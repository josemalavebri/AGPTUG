import { TIMEOUT } from "../constants/config.js";
import errors from "./errors.js";

// ─── URL ─────────────────────────────────────────────

function buildUrl(url, params) {
  if (!params || Object.keys(params).length === 0) {
    return url;
  }

  const query = new URLSearchParams(params).toString();

  return `${url}?${query}`;
}

// ─── Request ─────────────────────────────────────────

function buildHeaders(headers = {}) {
  return { ...headers };
}

function buildBody(body, headers) {
  if (body == null) {
    return undefined;
  }

  if (body instanceof FormData) {
    return body;
  }

  if (!headers["Content-Type"]) {
    headers["Content-Type"] = "application/json";
  }

  return JSON.stringify(body);
}

function buildRequestOptions(method, body, config = {}) {
  const headers = buildHeaders(config.headers);

  return {
    method,
    credentials: "same-origin",
    headers,
    body: buildBody(body, headers),
  };
}

// ─── Transport ───────────────────────────────────────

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

// ─── Response ────────────────────────────────────────

async function parseResponse(response) {
  if (response.status === 204) {
    return null;
  }

  const contentType = response.headers.get("content-type");

  if (!contentType?.includes("application/json")) {
    return null;
  }

  try {
    return await response.json();
  } catch {
    return null;
  }
}

async function handleResponse(response) {
  const data = await parseResponse(response);

  if (!response.ok) {
    throw errors.createBackendError(response.status, data);
  }

  return data;
}

// ─── Execution ───────────────────────────────────────

async function execute(method, url, body = null, config = {}) {
  const finalUrl = buildUrl(url, config.params);

  const options = buildRequestOptions(method, body, config);

  const response = await fetchWithTimeout(finalUrl, options);

  return handleResponse(response);
}

// ─── HTTP Methods ────────────────────────────────────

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
