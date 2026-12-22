const database = {
  lineas: [
    { id: 1, nombre: "Desarrollo", descripcion: null, activo: true },
    { id: 2, nombre: "Investigación", descripcion: null, activo: true },
  ],
  sublineas: [
    {
      id: 1,
      nombre: "Desarrollo de Software",
      descripcion: null,
      lineaInvestigacionId: 1,
      activo: true,
    },
    {
      id: 2,
      nombre: "Inteligencia Artificial",
      descripcion: null,
      lineaInvestigacionId: 2,
      activo: true,
    },
    {
      id: 3,
      nombre: "Bases de Datos",
      descripcion: null,
      lineaInvestigacionId: 1,
      activo: true,
    },
    {
      id: 4,
      nombre: "Redes y Telecomunicaciones",
      descripcion: null,
      lineaInvestigacionId: 1,
      activo: true,
    },
    {
      id: 5,
      nombre: "Ingeniería de Software",
      descripcion: null,
      lineaInvestigacionId: 1,
      activo: true,
    },
    {
      id: 6,
      nombre: "Seguridad Informática",
      descripcion: null,
      lineaInvestigacionId: 1,
      activo: true,
    },
  ],
  areasConocimiento: [
    { id: 1, nombre: "Desarrollo de software" },
    { id: 2, nombre: "Inteligencia artificial" },
    { id: 3, nombre: "Bases de datos" },
    { id: 4, nombre: "Redes y telecomunicaciones" },
    { id: 5, nombre: "Ingeniería de software" },
    { id: 6, nombre: "Seguridad informática" },
  ],
};

const nextIds = {
  linea: 3,
  sublinea: 7,
  areaConocimiento: 7,
};

const clone = (value) => structuredClone(value);

const createMockError = (message) => {
  const error = new Error(message);
  error.userMessage = message;
  return error;
};

const nextId = (entity) => nextIds[entity]++;

export { clone, createMockError, database, nextId };
