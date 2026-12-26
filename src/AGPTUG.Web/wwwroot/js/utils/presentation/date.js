const formatLocalizedDate = (value, options, fallback = "No disponible", invalid = fallback) => {
  if (!value) return fallback;
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return invalid;
  return new Intl.DateTimeFormat("es-EC", options).format(date);
};

const formatCalendarDate = (value, fallback = "No disponible") => {
  if (!value) return fallback;
  const [year, month, day] = value.split("-");
  return year && month && day ? `${day}/${month}/${year}` : value;
};

const formatMediumDateTime = (value) => {
  return formatLocalizedDate(value, { dateStyle: "medium", timeStyle: "short" }, "—");
};

const formatDate = (value) => {
  const date = formatLocalizedDate(value, { day: "2-digit", month: "short", year: "numeric" });
  if (date === "No disponible") return date;
  const time = formatLocalizedDate(value, { hour: "2-digit", minute: "2-digit", hour12: false });
  return `${date} · ${time}`;
};

const formatDateOnly = (value) => {
  return formatLocalizedDate(value, { day: "2-digit", month: "2-digit", year: "numeric" });
};

export { formatDate, formatDateOnly, formatCalendarDate, formatMediumDateTime, formatLocalizedDate };
