// ======================================================
// OBTENCIÓN DEL DOM
// ======================================================

const initPerfilUsuarioPageDom = (root) => {
  const dom = {};
  dom.elements = {
    formPerfil: root.getElementById("formPerfilUsuario"),
    formContrasena: root.getElementById("formCambiarContrasena"),
    seccionAcademica: root.getElementById("seccionAcademica"),
    cedula: root.getElementById("cedula"),
    nombres: root.getElementById("nombres"),
    apellidos: root.getElementById("apellidos"),
    correo: root.getElementById("correo"),
    correoInstitucional: root.getElementById("correoInstitucional"),
    telefono: root.getElementById("telefono"),
    tituloTercerNivel: root.getElementById("tituloTercerNivel"),
    tituloCuartoNivel: root.getElementById("tituloCuartoNivel"),
    tipoTrabajoTitulacionId: root.getElementById("tipoTrabajoTitulacionId"),
    areasConocimientoIds: root.getElementById("areasConocimientoIds"),
    contrasenaActual: root.getElementById("contrasenaActual"),
    nuevaContrasena: root.getElementById("nuevaContrasena"),
    confirmarContrasena: root.getElementById("confirmarContrasena")
  };
  dom.appRoot = root.querySelector("#app[data-page=\"perfilUsuarioPage\"]");
  return dom;
};

export default { initPerfilUsuarioPageDom };
