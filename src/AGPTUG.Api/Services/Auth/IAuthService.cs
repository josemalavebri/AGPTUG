using System.Security.Claims;
using AGPTUG.Api.Services.TokenService;
using AGPTUG.Models.Auth;

namespace AGPTUG.Api.Services.Auth;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(AuthUserRequestDto dto);
}


public sealed class AuthService(
    IJwtTokenService jwtTokenService) : IAuthService
{
    private readonly IJwtTokenService _jwtTokenService = jwtTokenService;

    public Task<AuthResponseDto> LoginAsync(AuthUserRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Correo))
        {
            throw new ArgumentException(
                "El correo es obligatorio.",
                nameof(dto));
        }

        // Usuario ficticio.
        var user = new AuthUserDto
        {
            IdUsuario = 1,
            Nombre = "José",
            Apellido = "Malavé",
            Correo = dto.Correo,
            IdRol = 1,
            Rol = "Administrador",
            IdDepartamento = 1
        };

        // Claims que se incluirán en el JWT.
        var claims = new List<Claim>
        {
            new("sub", user.IdUsuario.ToString()),
            new("name", user.Nombre),
            new("email", user.Correo),
            new("role", user.Rol)
        };

        var token = _jwtTokenService.GenerateToken(claims);

        var response = new AuthResponseDto
        {
            Data = user,
            Token = token
        };

        return Task.FromResult(response);
    }
}