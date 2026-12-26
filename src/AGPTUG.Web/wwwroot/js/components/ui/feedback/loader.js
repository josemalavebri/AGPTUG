const loader = (() => {
  let element = null;

  const init = () => {
    element = document.getElementById("globalLoader");

    if (!element) {
      throw new Error("Loader no encontrado");
    }
  };

  const show = () => {
    element.classList.remove("d-none");
  };

  const hide = () => {
    element.classList.add("d-none");
  };

  return {
    init,
    show,
    hide,
  };
})();

export default loader;
