using System.Security.Claims;
using AGPTUG.Shared.Enums;
using AGPTUG.Api.Infra.Exceptions;

namespace AGPTUG.Api.Services.User;

public sealed class CurrentUserService(
    IHttpContextAccessor httpContextAccessor)
{
    private readonly IHttpContextAccessor _httpContextAccessor =
        httpContextAccessor;

    private ClaimsPrincipal User =>
        _httpContextAccessor.HttpContext?.User
        ?? throw new ApiException(
            ErrorCode.Unauthorized,
            "Usuario no autenticado.");

    public int IdUsuario
    {
        get
        {
            var value = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out var idUsuario))
            {
                throw new ApiException(
                    ErrorCode.Unauthorized,
                    "Identidad de usuario inválida.");
            }

            return idUsuario;
        }
    }

    public Role RolUsuario
    {
        get
        {
            var value = User.FindFirstValue(
                ClaimTypes.Role);

            if (!Enum.TryParse<Role>(
                value,
                true,
                out var rol))
            {
                throw new ApiException(
                    ErrorCode.Unauthorized,
                    "Rol de usuario inválido.");
            }

            return rol;
        }
    }

    public string Nombre =>
        User.Identity?.Name
        ?? throw new ApiException(
            ErrorCode.Unauthorized,
            "Nombre de usuario no disponible.");
}