const isLocal =
  globalThis.window?.location.hostname === "localhost" ||
  globalThis.window?.location.hostname === "127.0.0.1";

const ENV = isLocal ? "development" : "production";

const CONFIG = {
  development: {
    API_BASE_URL: `${globalThis.window?.location.origin}/api`,
    TIMEOUT: 5000,
    ENABLE_LOGS: true,
  },
  production: {
    API_BASE_URL: "https://api.dominio.com/api",
    TIMEOUT: 5000,
    ENABLE_LOGS: false,
  },
};

const currentConfig = CONFIG[ENV];

export const API_BASE_URL = currentConfig.API_BASE_URL;
export const TIMEOUT = currentConfig.TIMEOUT;
export const ENABLE_LOGS = currentConfig.ENABLE_LOGS;
