const pages = {
  tesis: () => import("../pages/tesisPage.js"),
};

document.addEventListener("DOMContentLoaded", async () => {
  const app = document.getElementById("app");
  const pageName = app?.dataset.page;

  if (pageName && pages[pageName]) {
    console.log("PAGENAME" + pageName);
    const module = await pages[pageName]();
    module.default.init();
  }
});
