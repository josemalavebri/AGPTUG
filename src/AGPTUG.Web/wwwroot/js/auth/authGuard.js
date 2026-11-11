import authStorage from "./authStorage.js";

const init = () => {
  if (authStorage.isAuthenticated()) {
    return true;
  }

  window.location.href = "/Account/Login";

  return false;
};

export default {
  init,
};
