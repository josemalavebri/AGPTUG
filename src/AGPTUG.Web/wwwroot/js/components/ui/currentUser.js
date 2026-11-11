import authStorage from "../../auth/authStorage.js";

const getInitials = (user) => {
  const nombre = user?.nombre ?? "";
  const apellido = user?.apellido ?? "";

  const firstName = nombre.charAt(0);
  const firstLastName = apellido.charAt(0);

  return `${firstName}${firstLastName}`.toUpperCase();
};

const render = () => {
  const nameElement = document.getElementById("currentUserName");
  const roleElement = document.getElementById("currentUserRole");
  const avatarElement = document.getElementById("currentUserAvatar");

  if (!nameElement && !roleElement && !avatarElement) {
    return;
  }

  const user = authStorage.getUser();

  if (!user) {
    if (nameElement) nameElement.textContent = "";
    if (roleElement) roleElement.textContent = "";
    if (avatarElement) avatarElement.textContent = "--";
    return;
  }

  if (nameElement) {
    nameElement.textContent = `${user.nombre} ${user.apellido}`;
  }

  if (roleElement) {
    roleElement.textContent = user.rol;
  }

  if (avatarElement) {
    avatarElement.textContent = getInitials(user);
  }
};

export default {
  render,
};
