namespace AGPTUG.Business.Security;

public interface IAutorizadorOperaciones
{
    bool Can(UsuarioActor actor, Modulo modulo, Accion accion);

    void Require(UsuarioActor actor, Modulo modulo, Accion accion);

    void RequireAsignacion(
        UsuarioActor actor,
        AsignacionDetailResponseDto asignacion,
        Accion accion);
}
