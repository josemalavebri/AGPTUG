import { getUserName, getUserInitials } from "../../../utils/presentation/user.js";
import authStorage from "../../../auth/authStorage.js";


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
    nameElement.textContent = getUserName(user, "");
  }

  if (roleElement) {
    roleElement.textContent = user.rol;
  }

  if (avatarElement) {
    avatarElement.textContent = getUserInitials(user, "");
  }
};

export default {
  render,
};
