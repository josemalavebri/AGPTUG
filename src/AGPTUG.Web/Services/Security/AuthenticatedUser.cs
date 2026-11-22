using AGPTUG.Web.Services.Security.Provider;

namespace AGPTUG.Web.Services.Security.Auth;

public sealed class AuthenticatedUser : IAuthenticatedUser
{
    private readonly IHttpContextUserProvider httpContextUserProvider;

    public AuthenticatedUser(IHttpContextUserProvider currentUserContext)
    {
        httpContextUserProvider = currentUserContext;
    }

    public bool IsAuthenticated =>
        httpContextUserProvider.IsAuthenticated;

    public int IdUsuario
    {
        get
        {
            var value = httpContextUserProvider.GetClaim(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out var idUsuario))
            {
                throw new UnauthorizedWebException(
                    "No se pudo identificar al usuario autenticado.");
            }

            return idUsuario;
        }
    }

    public Role RolUsuario
    {
        get
        {
            var value = httpContextUserProvider.GetClaim(
                ClaimTypes.Role);

            if (!Enum.TryParse<Role>(value, true, out var rol) ||
                !Enum.IsDefined(rol))
            {
                throw new UnauthorizedWebException(
                    "No se pudo identificar el rol del usuario autenticado.");
            }

            return rol;
        }
    }

    public string Nombre =>
        httpContextUserProvider.Name ?? "Usuario";
}

