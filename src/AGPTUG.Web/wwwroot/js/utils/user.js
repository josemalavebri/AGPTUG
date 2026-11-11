const getUserName = (usuario) => {
  if (!usuario) {
    return "Usuario";
  }

  return (
    `${usuario.nombre ?? ""} ${usuario.apellido ?? ""}`.trim() || "Usuario"
  );
};

const getUserInitials = (usuario) => {
  if (!usuario) {
    return "U";
  }

  const nombre = usuario.nombre?.charAt(0) ?? "";
  const apellido = usuario.apellido?.charAt(0) ?? "";

  return `${nombre}${apellido}`.toUpperCase() || "U";
};

export { getUserName, getUserInitials };
