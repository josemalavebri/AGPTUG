import {
  clone,
  createMockError,
  database,
  nextId,
} from "./mocks/investigacionMockDatabase.js";

const normalizeName = (name) => name.trim().toLocaleLowerCase();

const validateName = (name) => {
  if (!name?.trim()) {
    throw createMockError("El nombre de la línea es obligatorio.");
  }

  if (name.trim().length > 150) {
    throw createMockError("El nombre no puede superar los 150 caracteres.");
  }
};

const validateDescription = (description) => {
  if (description && description.length > 500) {
    throw createMockError("La descripción no puede superar los 500 caracteres.");
  }
};

const ensureUniqueName = (name, excludedId = null) => {
  const normalizedName = normalizeName(name);
  const exists = database.lineas.some(
    (linea) =>
      linea.id !== excludedId &&
      normalizeName(linea.nombre) === normalizedName,
  );

  if (exists) {
    throw createMockError("Ya existe una línea con ese nombre.");
  }
};

const getAll = async () =>
  database.lineas.map((linea) => ({
    id: linea.id,
    nombre: linea.nombre,
    totalSublineas: database.sublineas.filter(
      (sublinea) => sublinea.lineaInvestigacionId === linea.id,
    ).length,
  }));

const getById = async (id) => {
  const linea = database.lineas.find((item) => item.id === Number(id));

  if (!linea) {
    throw createMockError("No se encontró la línea de investigación.");
  }

  return {
    id: linea.id,
    nombre: linea.nombre,
    descripcion: linea.descripcion,
    sublineas: database.sublineas
      .filter((sublinea) => sublinea.lineaInvestigacionId === linea.id)
      .map(({ id: sublineaId, nombre, descripcion }) => ({
        id: sublineaId,
        nombre,
        descripcion,
        lineaInvestigacionId: linea.id,
      })),
  };
};

const create = async (request) => {
  validateName(request.nombre);
  validateDescription(request.descripcion);
  ensureUniqueName(request.nombre);

  const linea = {
    id: nextId("linea"),
    nombre: request.nombre.trim(),
    descripcion: request.descripcion?.trim() || null,
    activo: true,
  };

  database.lineas.push(linea);
  return clone(linea);
};

const update = async (id, request) => {
  const linea = database.lineas.find((item) => item.id === Number(id));

  if (!linea) {
    throw createMockError("No se encontró la línea de investigación.");
  }

  validateName(request.nombre);
  validateDescription(request.descripcion);
  ensureUniqueName(request.nombre, linea.id);

  linea.nombre = request.nombre.trim();
  linea.descripcion = request.descripcion?.trim() || null;

  return clone(linea);
};

const remove = async (id) => {
  const index = database.lineas.findIndex((item) => item.id === Number(id));

  if (index < 0) {
    throw createMockError("No se encontró la línea de investigación.");
  }

  const hasSublineas = database.sublineas.some(
    (sublinea) => sublinea.lineaInvestigacionId === Number(id),
  );

  if (hasSublineas) {
    throw createMockError(
      "No se puede eliminar la línea mientras tenga sublíneas asociadas.",
    );
  }

  database.lineas.splice(index, 1);
};

export default {
  getAll,
  getById,
  create,
  update,
  delete: remove,
};
