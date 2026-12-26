import { normalizeSearchText } from "../utils/presentation/text.js";

// Etiquetas y presentación de estados de revisión.
const REVIEW_STATUS = {
  "Pendiente": { label: "Pendiente", tone: "secondary", reviewerTone: "warning" },
  "En proceso": { label: "En proceso", tone: "primary", reviewerTone: "info" },
  "Cambio": { label: "Cambio de revisor", tone: "warning", reviewerTone: "danger", historyText: " text-dark" },
  "Pendiente-Estudiante": { label: "Pendiente del estudiante", tone: "info", reviewerTone: "secondary", historyText: " text-dark" },
  "Aprobado": { label: "Aprobado", tone: "success" },
  "Rechazado": { label: "Rechazado", tone: "danger" },
};

const REVIEW_STATUS_BY_KEY = new Map(Object.entries(REVIEW_STATUS).map(([name, status]) => [
  normalizeSearchText(name), status,
]));

const subtleBadgeClass = (tone, emphasis = tone === "warning" || tone === "info") => {
  return "bg-" + tone + "-subtle text-" + tone + (emphasis ? "-emphasis" : "");
};

const reviewListStatuses = Object.fromEntries(Object.entries(REVIEW_STATUS).map(([name, status]) => [
  name, { nombre: status.label, clase: subtleBadgeClass(status.tone) },
]));

const getReviewHistoryClass = (state) => {
  const status = Object.hasOwn(REVIEW_STATUS, state) ? REVIEW_STATUS[state] : null;
  return "bg-" + (status?.tone ?? "secondary") + (status?.historyText ?? "");
};

const REVIEW_STATUS_BY_ID = [
  null, "Pendiente", "En proceso", "Cambio", "Pendiente-Estudiante", "Aprobado", "Rechazado",
];

const getPilotReviewClass = (id) => {
  const status = REVIEW_STATUS_BY_ID[id];
  const tone = status === "Pendiente-Estudiante" ? "warning" : REVIEW_STATUS[status]?.tone;
  return "text-bg-" + (tone ?? "secondary");
};

const getReviewerBadgeClass = (state) => {
  const status = REVIEW_STATUS_BY_KEY.get(normalizeSearchText(state));
  return subtleBadgeClass(status?.reviewerTone ?? status?.tone ?? "secondary", true);
};

const getReviewProgressClass = (state, { assignmentList = false } = {}) => {
  const key = normalizeSearchText(state);
  if (key.includes(assignmentList ? "aprob" : "aprobado")) return subtleBadgeClass("success");
  if (key.includes(assignmentList ? "rechaz" : "rechazado")) return subtleBadgeClass("danger");
  if (assignmentList) {
    if (["observ", "pendient", "cambio"].some((part) => key.includes(part))) return subtleBadgeClass("warning");
  } else {
    if (key.includes("proceso")) return subtleBadgeClass("primary");
    if (key.includes("estudiante") || key.includes("pendiente")) return subtleBadgeClass("warning");
  }
  return subtleBadgeClass("secondary");
};

export { reviewListStatuses, getReviewHistoryClass, getReviewerBadgeClass, getReviewProgressClass, getPilotReviewClass };
