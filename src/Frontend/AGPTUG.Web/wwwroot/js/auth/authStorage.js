const STORAGE_KEY = "sgts_session";


const setSession = (data, token) => {
  const session = {
    user: data,
    token,
  };

  sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
};

const getSession = () => {
  const session = sessionStorage.getItem(STORAGE_KEY);

  if (!session) {
    return null;
  }

  try {
    return JSON.parse(session);
  } catch {
    removeSession();
    return null;
  }
};


const getUser = () => {
  const session = getSession();

  return session?.user ?? null;
};

const getToken = () => {
  const session = getSession();

  return session?.token ?? null;
};

const getAuthorizationHeader = () => {
  const token = getToken();

  if (!token) {
    return {};
  }

  return {
    Authorization: `Bearer ${token}`,
  };
};


const isAuthenticated = () => {
  return getToken() !== null;
};

const removeSession = () => {
  sessionStorage.removeItem(STORAGE_KEY);
};

export default {
  setSession,
  getSession,
  getUser,
  getToken,
  getAuthorizationHeader,
  isAuthenticated,
  removeSession,
};
