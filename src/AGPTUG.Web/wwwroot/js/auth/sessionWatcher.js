import httpClient from "../infrastructure/httpClient.js";
import { API_BASE_URL } from "../constants/config.js";
import { API_ROUTES } from "../constants/apiRoutes.js";
import sessionExpired from "../components/ui/session/sessionExpired.js";

const RETRY_DELAY = 15000;
const EXPIRATION_MARGIN = 1000;
let started = false;

const scheduleCheck = (delay) => {
  console.log("[AGPTUG sesión] Próxima comprobación programada", {
    enSegundos: Math.round(delay / 1000),
    horaLocal: new Date(Date.now() + delay).toLocaleTimeString(),
  });
  setTimeout(checkSession, Math.min(delay, 2147483647));
};

const checkSession = async () => {
  console.log("[AGPTUG sesión] Consultando vigencia", `${API_BASE_URL}${API_ROUTES.auth.session}`);
  try {
    const response = await httpClient.get(`${API_BASE_URL}${API_ROUTES.auth.session}`);
    const remaining = response?.data?.remainingMilliseconds;
    console.log("[AGPTUG sesión] Vigencia recibida", {
      restanteEnSegundos: Number.isFinite(remaining) ? Math.round(remaining / 1000) : null,
      datoValido: Number.isFinite(remaining) && remaining >= 0,
    });
    if (!Number.isFinite(remaining) || remaining < 0) {
      scheduleCheck(RETRY_DELAY);
      return;
    }

    scheduleCheck(remaining + EXPIRATION_MARGIN);
  } catch (error) {
    console.log("[AGPTUG sesión] Falló la comprobación", {
      estadoHTTP: error?.status ?? null,
      codigo: error?.code ?? null,
    });
    if (error?.status === 401) {
      console.log("[AGPTUG sesión] Sesión vencida; solicitando modal");
      void sessionExpired.show();
      return;
    }

    scheduleCheck(RETRY_DELAY);
  }
};

const init = () => {
  const layoutAutenticado = Boolean(document.getElementById("appShell"));
  console.log("[AGPTUG sesión] Inicialización del monitor", { iniciado: started, layoutAutenticado });
  if (started || !layoutAutenticado) return;
  started = true;
  void checkSession();
};

export default { init };
