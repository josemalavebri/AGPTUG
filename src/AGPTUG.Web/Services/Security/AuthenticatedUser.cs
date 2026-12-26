namespace AGPTUG.Web.Services.Security;

public sealed class AuthenticatedUser : IAuthenticatedUser
{
    private readonly IHttpContextUserProvider _httpContextUserProvider;

    public AuthenticatedUser(IHttpContextUserProvider currentUserContext)
    {
        _httpContextUserProvider = currentUserContext;
    }

    public bool IsAuthenticated => _httpContextUserProvider.IsAuthenticated;

    public UsuarioActor Usuario
    {
        get
        {
            if (!IsAuthenticated)
                throw new UnauthorizedWebException("El usuario no está autenticado.");

            return new UsuarioActor(ObtenerId(), ObtenerRoles());
        }
    }

    private int ObtenerId()
    {
        var value = _httpContextUserProvider.GetClaim(ClaimTypes.NameIdentifier);

        if (int.TryParse(value, out var id) && id > 0)
            return id;

        throw new UnauthorizedWebException(
            "No se pudo identificar al usuario autenticado.");
    }

    private IReadOnlySet<Role> ObtenerRoles()
    {
        var roles = new HashSet<Role>();

        foreach (var value in _httpContextUserProvider.GetClaims(ClaimTypes.Role))
        {
            if (!Enum.TryParse<Role>(value, true, out var rol) ||
                !Enum.IsDefined(rol))
            {
                throw new UnauthorizedWebException(
                    "No se pudo identificar el rol del usuario autenticado.");
            }

            roles.Add(rol);
        }

        if (roles.Count == 0)
            throw new UnauthorizedWebException(
                "No se pudo identificar el rol del usuario autenticado.");

        return roles;
    }

    public string Nombre =>
        _httpContextUserProvider.Name ?? "Usuario";
}

