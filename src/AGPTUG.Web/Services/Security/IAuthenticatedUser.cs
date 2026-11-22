namespace AGPTUG.Web.Services.Security;

public interface IAuthenticatedUser
{
    bool IsAuthenticated { get; }

    int IdUsuario { get; }

    Role RolUsuario { get; }

    string Nombre { get; }
}