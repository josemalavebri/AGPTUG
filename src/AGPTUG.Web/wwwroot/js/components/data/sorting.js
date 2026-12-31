const DEFAULT_ORDER = "Desc";

const validateDom = (dom) => Boolean(dom?.sortSelect);

const init = (dom, onChange) => {
  if (!validateDom(dom) || typeof onChange !== "function")
    return null;
  const context = { dom, onChange };
  dom.sortSelect.value = DEFAULT_ORDER;
  dom.sortSelect.addEventListener("change", () => onChange(getDirection(context)));
  return context;
};

const getDirection = (context) => context.dom.sortSelect.value === "Asc" ? "Asc" : DEFAULT_ORDER;

const reset = (context) => {
  context.dom.sortSelect.value = DEFAULT_ORDER;
};

const latest = async (context, request) => {
  const requestId = (context.requestId ?? 0) + 1;
  context.requestId = requestId;
  try {
    const value = await request();
    return { current: requestId === context.requestId, value };
  } catch (error) {
    if (requestId !== context.requestId)
      return { current: false };
    throw error;
  }
};

const initPage = (root, onChange, resetSelector) => {
  const context = init({ sortSelect: root.querySelector("#sortFilter") }, onChange);
  if (context && resetSelector) {
    root.querySelector(resetSelector)?.addEventListener("click", () => {
      const changed = getDirection(context) === "Asc";
      reset(context);
      if (changed) return onChange();
    }, { capture: true });
  }
  return context;
};

export default { init, initPage, getDirection, reset, latest, validateDom };
