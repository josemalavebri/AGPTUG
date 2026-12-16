import authStorage from "./authStorage.js";

const init = () => {
  if (authStorage.hasUser()) {
    return true;
  }

  window.location.href = "/Auth/Index";

  return false;
};

export default {
  init,
};
