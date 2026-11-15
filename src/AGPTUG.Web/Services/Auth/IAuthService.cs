using AGPTUG.Models.Auth;

namespace AGPTUG.Web.Services.Auth;

public interface IAuthService
{
    Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto);
}

public sealed class MockAuthService : IAuthService
{
    public Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto)
    {
        var user = new AuthUserDto
        {
            IdUsuario = 1,
            Nombre = "Usuario",
            Apellido = "Administrador",
            Correo = dto.Correo,
            IdRol = 1,
            Rol = "Administrador",
            IdDepartamento = null
        };

        return Task.FromResult(user);
    }
}
