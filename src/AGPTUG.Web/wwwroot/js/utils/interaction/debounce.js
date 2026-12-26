const debounce = (callback, delay) => {
  let timeoutId;

  const cancel = () => {
    clearTimeout(timeoutId);
    timeoutId = undefined;
  };

  const schedule = (...args) => {
    cancel();
    timeoutId = setTimeout(() => {
      timeoutId = undefined;
      return callback(...args);
    }, delay);
    return true;
  };

  schedule.cancel = cancel;
  return schedule;
};

export default debounce;
