using AGPTUG.Shared.Security;

namespace AGPTUG.Web.Infrastructure.Authorization;

public interface IAutorizadorOperaciones
{
    bool Can(UsuarioActor actor, Modulo modulo, Accion accion);

    void Require(UsuarioActor actor, Modulo modulo, Accion accion);

}
