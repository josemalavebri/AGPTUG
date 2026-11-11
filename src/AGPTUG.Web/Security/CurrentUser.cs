using AGPTUG.Shared.Enums;
using System.Security.Claims;

namespace AGPTUG.Web.Security;

public sealed class CurrentUser
{
    private readonly ICurrentPrincipal _currentPrincipal;

    public CurrentUser(
        ICurrentPrincipal currentPrincipal)
    {
        _currentPrincipal = currentPrincipal;
    }

    public int IdUsuario
    {
        get
        {
            var value = _currentPrincipal.User
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out var idUsuario))
                throw new UnauthorizedAccessException();

            return idUsuario;
        }
    }

    public Role RolUsuario
    {
        get
        {
            var value = _currentPrincipal.User
                .FindFirstValue(ClaimTypes.Role);

            if (!Enum.TryParse<Role>(
                value,
                true,
                out var rol))
            {
                throw new UnauthorizedAccessException();
            }

            return rol;
        }
    }

    public string Nombre =>
        _currentPrincipal.User.Identity?.Name
        ?? "Usuario";
}