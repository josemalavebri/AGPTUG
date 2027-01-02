const DEFAULT_ORDER = "Desc";

const validateDom = (dom) => Boolean(dom?.sortSelect);

const init = (dom, onChange) => {
  if (!validateDom(dom) || typeof onChange !== "function") {
    return null;
  }

  const context = { dom, onChange };
  dom.sortSelect.value = DEFAULT_ORDER;
  initChangeEvent(context);
  return context;
};

const initChangeEvent = (context) => {
  context.dom.sortSelect.addEventListener("change", () => context.onChange(getDirection(context)));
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
  const dom = {
    sortSelect: root.querySelector("#sortFilter"),
    resetButton: resetSelector ? root.querySelector(resetSelector) : null,
  };
  const context = init(dom, onChange);
  if (context) {
    initResetEvent(context);
  }
  return context;
};

const initResetEvent = (context) => {
  context.dom.resetButton?.addEventListener("click", handleReset.bind(null, context), { capture: true });
};

const handleReset = (context) => {
  const changed = getDirection(context) === "Asc";
  reset(context);
  if (changed) {
    const result = context.onChange();
    return result;
  }
};

export default { init, initPage, getDirection, reset, latest, validateDom };
