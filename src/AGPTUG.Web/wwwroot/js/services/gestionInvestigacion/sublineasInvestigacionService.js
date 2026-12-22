import {
  clone,
  createMockError,
  database,
  nextId,
} from "./mocks/investigacionMockDatabase.js";

const normalizeName = (name) => name.trim().toLocaleLowerCase();

const validateRequest = (request) => {
  if (!request.nombre?.trim()) {
    throw createMockError("El nombre de la sublínea es obligatorio.");
  }

  if (request.nombre.trim().length > 150) {
    throw createMockError("El nombre no puede superar los 150 caracteres.");
  }

  if (request.descripcion && request.descripcion.length > 500) {
    throw createMockError("La descripción no puede superar los 500 caracteres.");
  }

  const lineaId = Number(request.lineaInvestigacionId);
  const lineaExists = database.lineas.some((linea) => linea.id === lineaId);

  if (!Number.isInteger(lineaId) || !lineaExists) {
    throw createMockError("Seleccione una línea de investigación válida.");
  }
};

const ensureUniqueName = (request, excludedId = null) => {
  const normalizedName = normalizeName(request.nombre);
  const lineaId = Number(request.lineaInvestigacionId);
  const exists = database.sublineas.some(
    (sublinea) =>
      sublinea.id !== excludedId &&
      sublinea.lineaInvestigacionId === lineaId &&
      normalizeName(sublinea.nombre) === normalizedName,
  );

  if (exists) {
    throw createMockError(
      "Ya existe una sublínea con ese nombre dentro de la línea seleccionada.",
    );
  }
};

const getAll = async () =>
  database.sublineas.map((sublinea) => ({
    id: sublinea.id,
    nombre: sublinea.nombre,
    descripcion: sublinea.descripcion,
    lineaInvestigacionId: sublinea.lineaInvestigacionId,
  }));

const getByLineaId = async (lineaId) => {
  const linea = database.lineas.find((item) => item.id === Number(lineaId));

  if (!linea) {
    throw createMockError("No se encontró la línea de investigación.");
  }

  return database.sublineas
    .filter((sublinea) => sublinea.lineaInvestigacionId === linea.id)
    .map(({ id, nombre, descripcion, lineaInvestigacionId }) => ({
      id,
      nombre,
      descripcion,
      lineaInvestigacionId,
    }));
};

const getById = async (id) => {
  const sublinea = database.sublineas.find((item) => item.id === Number(id));

  if (!sublinea) {
    throw createMockError("No se encontró la sublínea de investigación.");
  }

  return clone(sublinea);
};

const create = async (request) => {
  validateRequest(request);
  ensureUniqueName(request);

  const sublinea = {
    id: nextId("sublinea"),
    nombre: request.nombre.trim(),
    descripcion: request.descripcion?.trim() || null,
    lineaInvestigacionId: Number(request.lineaInvestigacionId),
    activo: true,
  };

  database.sublineas.push(sublinea);
  return clone(sublinea);
};

const update = async (id, request) => {
  const sublinea = database.sublineas.find((item) => item.id === Number(id));

  if (!sublinea) {
    throw createMockError("No se encontró la sublínea de investigación.");
  }

  validateRequest(request);
  ensureUniqueName(request, sublinea.id);

  sublinea.nombre = request.nombre.trim();
  sublinea.descripcion = request.descripcion?.trim() || null;
  sublinea.lineaInvestigacionId = Number(request.lineaInvestigacionId);

  return clone(sublinea);
};

const remove = async (id) => {
  const index = database.sublineas.findIndex(
    (item) => item.id === Number(id),
  );

  if (index < 0) {
    throw createMockError("No se encontró la sublínea de investigación.");
  }

  database.sublineas.splice(index, 1);
};

export default {
  getAll,
  getByLineaId,
  getById,
  create,
  update,
  delete: remove,
};
