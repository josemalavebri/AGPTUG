const DEFAULT_ORDER = "reciente";

const validateDom = (dom) => Boolean(dom?.sortSelect);

const init = (dom, onChange) => {
  if (!validateDom(dom) || typeof onChange !== "function")
    return null;
  const context = { dom, onChange };
  dom.sortSelect.value = DEFAULT_ORDER;
  dom.sortSelect.addEventListener("change", () => onChange(getOrder(context)));
  return context;
};

const getOrder = (context) => context.dom.sortSelect.value === "antiguo" ? "antiguo" : DEFAULT_ORDER;

const reset = (context) => {
  context.dom.sortSelect.value = DEFAULT_ORDER;
};

export default { init, getOrder, reset, validateDom };
