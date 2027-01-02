// El transporte y el arranque comparten un único indicador por documento.
let element = null;

const init = (root = document) => {
  element = root.getElementById("globalLoader");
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

export default { init, show, hide };
