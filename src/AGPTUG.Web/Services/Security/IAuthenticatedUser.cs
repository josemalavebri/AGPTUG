namespace AGPTUG.Web.Services.Security;

public interface IAuthenticatedUser
{
    bool IsAuthenticated { get; }

    UsuarioActor Usuario { get; }

    string Nombre { get; }
}
