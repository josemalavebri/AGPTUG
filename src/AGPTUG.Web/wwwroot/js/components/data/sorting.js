const DEFAULT_ORDER = "reciente";

const validateDom = (dom) => Boolean(dom?.sortSelect);

const init = (dom, onChange) => {
  if (!validateDom(dom) || typeof onChange !== "function")
    return null;
  const initialOrder = dom.sortSelect.querySelector('option[value="reciente"]') ? DEFAULT_ORDER : "Desc";
  const context = { dom, onChange, initialOrder };
  dom.sortSelect.value = initialOrder;
  dom.sortSelect.addEventListener("change", () => onChange(getOrder(context)));
  return context;
};

const getOrder = (context) => ["antiguo", "Asc"].includes(context.dom.sortSelect.value) ? "antiguo" : DEFAULT_ORDER;

const getDirection = (context) => getOrder(context) === "antiguo" ? "Asc" : "Desc";

const reset = (context) => {
  context.dom.sortSelect.value = context.initialOrder;
};

const initPage = (root, onChange, resetSelector) => {
  const context = init({ sortSelect: root.querySelector("#sortFilter") }, onChange);
  if (context && resetSelector) {
    root.querySelector(resetSelector)?.addEventListener("click", () => {
      const changed = getOrder(context) === "antiguo";
      reset(context);
      if (changed) void onChange();
    });
  }
  return context;
};

export default { init, initPage, getOrder, getDirection, reset, validateDom };
