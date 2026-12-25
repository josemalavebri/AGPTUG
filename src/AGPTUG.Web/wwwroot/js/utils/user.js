const getUserName = (usuario, fallback = "Usuario") => {
  if (!usuario) {
    return fallback;
  }

  return (
    `${usuario.nombre ?? ""} ${usuario.apellido ?? ""}`.trim() || fallback
  );
};

const getUserInitials = (usuario) => {
  if (!usuario) {
    return fallback;
  }

  const nombre = usuario.nombre?.charAt(0) ?? "";
  const apellido = usuario.apellido?.charAt(0) ?? "";

  return `${nombre}${apellido}`.toUpperCase() || fallback;
};

export { getUserName, getUserInitials };
