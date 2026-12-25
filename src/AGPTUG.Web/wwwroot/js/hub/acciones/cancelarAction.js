// ======================================================
// CANCELACIÓN DE LA COMPARACIÓN
// ======================================================

const cancelar = async (context) => {
  if (!context.state.buscando || context.state.cancelando) {
    return { success: false, reason: "busy" };
  }
  context.state.cancelando = true;
  context.dom.btnCancelar.disabled = true;
  context.render.establecerCancelacion(context.renderer, true);
  await context.connection.invoke("CancelarBusqueda");
  return { success: true };
};

export default { cancelar };
