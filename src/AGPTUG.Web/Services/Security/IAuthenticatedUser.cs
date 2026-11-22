namespace AGPTUG.Web.Services.Security.Auth;

public interface IAuthenticatedUser
{
    bool IsAuthenticated { get; }

    int IdUsuario { get; }

    Role RolUsuario { get; }

    string Nombre { get; }
}