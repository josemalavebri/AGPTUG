// ======================================================
// INICIO DE LA COMPARACIÓN
// ======================================================

const buscar = async (context) => {
  const nombre = context.dom.input.value.trim();
  if (!nombre) {
    context.dom.input.focus();
    return { success: false, reason: "invalid" };
  }
  if (context.connection.state !== "Connected") {
    return { success: false, reason: "disconnected" };
  }
  if (context.state.buscando)
    return { success: false, reason: "busy" };
  context.state.buscando = true;
  context.state.cancelando = false;
  context.state.resultados = [];
  context.dom.btnBuscar.disabled = true;
  context.dom.btnCancelar.disabled = false;
  context.render.iniciarBusqueda(context.renderer);
  await context.connection.send("CompararPropuestasNombre", nombre);
  return { success: true };
};

export default { buscar };
