const getRoleName = (role) => typeof role === "string" ? role : role?.nombre ?? "";

const getRoleClass = (role) => {
  const name = getRoleName(role).trim().toLocaleLowerCase("es");
  switch (name) {
    case "revisor": return "usuario-rol--revisor";
    case "coordinador": return "usuario-rol--coordinador";
    case "administrador": return "usuario-rol--administrador";
    case "dev": return "usuario-rol--dev";
    default: return "usuario-rol--otro";
  }
};

export { getRoleName, getRoleClass };
