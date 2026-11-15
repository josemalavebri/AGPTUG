const STORAGE_KEY = "AGPTUG_user";

const setUser = (user) => {
  sessionStorage.setItem(STORAGE_KEY, JSON.stringify(user));
};

const getUser = () => {
  const user = sessionStorage.getItem(STORAGE_KEY);

  if (!user) {
    return null;
  }

  try {
    return JSON.parse(user);
  } catch {
    removeUser();
    return null;
  }
};

const hasUser = () => getUser() !== null;

const removeUser = () => {
  sessionStorage.removeItem(STORAGE_KEY);
};

export default {
  setUser,
  getUser,
  hasUser,
  removeUser,
};
