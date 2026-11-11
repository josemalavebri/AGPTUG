const formatDate = (date) => {
  if (!date) {
    return "No disponible";
  }

  const value = new Date(date);

  return (
    value.toLocaleDateString("es-EC", {
      day: "2-digit",
      month: "short",
      year: "numeric",
    }) +
    " · " +
    value.toLocaleTimeString("es-EC", {
      hour: "2-digit",
      minute: "2-digit",
      hour12: false,
    })
  );
};

const formatDateOnly = (date) => {
  if (!date) {
    return "No disponible";
  }

  const value = new Date(date);

  return value.toLocaleDateString("es-EC", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
};

export { formatDate, formatDateOnly };
