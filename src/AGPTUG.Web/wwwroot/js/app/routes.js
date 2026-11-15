const pages = {
  // Auth
  pageLogin: () => import("../pages/auth/login/pageLogin.js"),

};

const publicPages = [
  "pageLogin",
  "pageNotFound",
  "pageError",
  "pageAccessDenied",
];

export { pages, publicPages };
