import authStorage from "./authStorage.js";

const init = () => {
  if (authStorage.hasUser()) {
    return true;
  }

  window.location.href = "/Account/Index";

  return false;
};

export default {
  init,
};
