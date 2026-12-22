import {
  clone,
  createMockError,
  database,
  nextId,
} from "./mocks/investigacionMockDatabase.js";

const normalizeName = (name) => name.trim().toLocaleLowerCase();

const validateName = (name) => {
  if (!name?.trim()) {
    throw createMockError("El nombre del área es obligatorio.");
  }

  if (name.trim().length > 150) {
    throw createMockError("El nombre no puede superar los 150 caracteres.");
  }
};

const ensureUniqueName = (name, excludedId = null) => {
  const normalizedName = normalizeName(name);
  const exists = database.areasConocimiento.some(
    (area) =>
      area.id !== excludedId &&
      normalizeName(area.nombre) === normalizedName,
  );

  if (exists) {
    throw createMockError("Ya existe un área con ese nombre.");
  }
};

const getAll = async () => clone(database.areasConocimiento);

const getById = async (id) => {
  const area = database.areasConocimiento.find(
    (item) => item.id === Number(id),
  );

  if (!area) {
    throw createMockError("No se encontró el área de conocimiento.");
  }

  return clone(area);
};

const create = async (request) => {
  validateName(request.nombre);
  ensureUniqueName(request.nombre);

  const area = {
    id: nextId("areaConocimiento"),
    nombre: request.nombre.trim(),
  };

  database.areasConocimiento.push(area);
  return clone(area);
};

const update = async (id, request) => {
  const area = database.areasConocimiento.find(
    (item) => item.id === Number(id),
  );

  if (!area) {
    throw createMockError("No se encontró el área de conocimiento.");
  }

  validateName(request.nombre);
  ensureUniqueName(request.nombre, area.id);
  area.nombre = request.nombre.trim();

  return clone(area);
};

const remove = async (id) => {
  const index = database.areasConocimiento.findIndex(
    (item) => item.id === Number(id),
  );

  if (index < 0) {
    throw createMockError("No se encontró el área de conocimiento.");
  }

  database.areasConocimiento.splice(index, 1);
};

export default {
  getAll,
  getById,
  create,
  update,
  delete: remove,
};
