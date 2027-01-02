import { getRoleName, getRoleClass } from "./usuarioRolStyles.js";

// ======================================================
// DEPENDENCIAS Y ESTADO
// ======================================================

const validateDom = (dom) => Boolean(dom?.modalElement && dom.perfilSection &&
  dom.perfilFields && dom.sinPerfilNotice &&
  dom.modalElement.querySelector('[data-detail="usuarioId"]'));

const init = (dom, dependencies) => {
  if (!validateDom(dom) || !dependencies.bootstrap?.Modal) {
    return null;
  }
  return {
    dom,
    state: { modal: dependencies.bootstrap.Modal.getOrCreateInstance(dom.modalElement) }
  };
};

// ======================================================
// PRESENTACIÓN DEL DETALLE
// ======================================================

const hasData = (value) => value !== null && value !== undefined && String(value).trim() !== "";

const formatDate = (value) => {
  if (!value) return null;
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? null : new Intl.DateTimeFormat("es-EC", {
    dateStyle: "medium", timeStyle: "short"
  }).format(date);
};

const write = (context, field, value) => {
  const element = context.dom.modalElement.querySelector(`[data-detail="${field}"]`);
  if (!element) return;
  element.replaceChildren();
  if (hasData(value)) {
    element.textContent = String(value);
    return;
  }
  const badge = context.dom.modalElement.ownerDocument.createElement("span");
  badge.className = "badge border-0 bg-secondary-subtle text-secondary-emphasis";
  badge.textContent = "No";
  element.appendChild(badge);
};

const writeCollection = (context, field, values, variant) => {
  const names = Array.isArray(values) ? values.filter(hasData) : [];
  if (!names.length) {
    write(context, field, null);
    return;
  }
  const element = context.dom.modalElement.querySelector(`[data-detail="${field}"]`);
  if (!element) return;
  const document = context.dom.modalElement.ownerDocument;
  const list = document.createElement("ul");
  list.className = `usuario-detalle__tokens usuario-detalle__tokens--${variant}`;
  names.forEach(name => {
    const item = document.createElement("li");
    item.className = field === "roles"
      ? `usuario-detalle__token usuario-rol ${getRoleClass(name)}`
      : "usuario-detalle__token";
    item.textContent = String(name);
    list.appendChild(item);
  });
  element.replaceChildren(list);
};

const render = (context, usuario, perfil) => {
  write(context, "nombreCompleto", [usuario.nombres, usuario.apellidos].filter(hasData).join(" "));
  write(context, "usuarioId", usuario.id);
  write(context, "fechaCreacion", formatDate(usuario.fechaCreacion));
  writeCollection(context, "roles", usuario.roles?.map(getRoleName), "roles");

  write(context, "cedula", usuario.cedula);
  write(context, "nombres", usuario.nombres);
  write(context, "apellidos", usuario.apellidos);
  write(context, "correoPersonal", usuario.correoPersonal);
  write(context, "correoInstitucional", usuario.correoInstitucional);
  write(context, "telefono", usuario.telefono);
  write(context, "carrera", usuario.carrera || usuario.carreraId);

  context.dom.perfilFields.classList.toggle("d-none", !perfil);
  context.dom.sinPerfilNotice.classList.toggle("d-none", Boolean(perfil));
  write(context, "tituloTercerNivel", perfil?.tituloTercerNivel);
  write(context, "tituloCuartoNivel", perfil?.tituloCuartoNivel);
  write(context, "tipoTrabajoTitulacion", perfil?.tipoTrabajoTitulacion);
  writeCollection(context, "areasConocimiento", perfil?.areasConocimiento, "areas");
  context.state.modal.show();
};

export default { init, validateDom, render };

