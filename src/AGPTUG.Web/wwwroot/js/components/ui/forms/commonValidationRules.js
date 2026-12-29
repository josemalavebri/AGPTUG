const text = (value, field, maxLength, { required = true } = {}) => {
  if (!value)
    return required ? `El valor de «${field}» es obligatorio.` : null;
  if (value.length > maxLength)
    return `El valor de «${field}» no puede superar los ${maxLength} caracteres.`;
  return null;
};

const personName = (value, field) => {
  const message = text(value, field, 100);
  if (message)
    return message;
  if (!/^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$/u.test(value))
    return `El valor de «${field}» contiene caracteres no válidos.`;
  return null;
};

const digits = (value, field) => {
  if (!value)
    return `${field} es obligatorio.`;
  if (!/^[0-9]{10}$/.test(value))
    return `${field} debe contener exactamente 10 dígitos.`;
  return null;
};

const email = (value, { required = false, field = "El correo" } = {}) => {
  if (!value)
    return required ? `El valor de «${field}» es obligatorio.` : null;
  if (value.length > 150)
    return `El valor de «${field}» no puede superar los 150 caracteres.`;
  if (/\r|\n/.test(value) || !/^[^@\s]+@[^@\s]+$/.test(value))
    return "El correo no tiene un formato válido.";
  return null;
};

const positiveId = (value, field) =>
  Number.isInteger(value) && value > 0 ? null : `${field} debe ser mayor que cero.`;

const strongPassword = (value) => {
  if (!value)
    return "La contraseña es obligatoria.";
  if (value.length < 8)
    return "La contraseña debe tener al menos 8 caracteres.";
  if (!/\p{Lu}/u.test(value))
    return "La contraseña debe incluir una mayúscula.";
  if (!/\p{Ll}/u.test(value))
    return "La contraseña debe incluir una minúscula.";
  if (!/[0-9]/.test(value))
    return "La contraseña debe incluir un número.";
  return null;
};

const positiveDistinctIds = (values, singular, plural) => {
  if (!Array.isArray(values) || values.length === 0)
    return `Debe seleccionar al menos un ${singular}.`;
  if (values.some((value) => !Number.isInteger(value) || value <= 0))
    return `Los identificadores de ${plural} deben ser mayores que cero.`;
  if (new Set(values).size !== values.length)
    return `No se permiten ${plural} duplicados.`;
  return null;
};

export default { text, personName, digits, email, positiveId, strongPassword, positiveDistinctIds };
