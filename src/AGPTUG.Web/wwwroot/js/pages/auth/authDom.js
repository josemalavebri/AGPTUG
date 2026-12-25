// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initAuthPageDom = (root) => {
  const dom = {};
  dom.form = root.getElementById("loginForm");
  dom.errorAlert = root.getElementById("loginErrorAlert");
  dom.correoElement = root.getElementById("correo");
  dom.passwordElement = root.getElementById("password");
  dom.appElement = root.getElementById("app");
  dom.appRoot = root.querySelector("#app[data-page=\"authPage\"]");
  return dom;
};

export default { initAuthPageDom };
