
using AGPTUG.Web.Common.Exceptions;
using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.Auth.Response;
using AGPTUG.Models.Auth.Request;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AGPTUG.Web.Services.Auth;

public sealed class WebAuthenticationService(
    IAuthService authService,
    ICookieAuthenticationService cookieService)
    : IWebAuthenticationService
{
    private readonly IAuthService _authService = authService;
    private readonly ICookieAuthenticationService _cookieService = cookieService;

    public async Task<AuthUserResponseDto> LoginAsync(
        AuthLoginRequestDto request)
    {
        var identificador = request.Identificador;
        var password = request.Password;

        var isVerified = await _authService.VerifyCredentialsAsync(
            identificador,
            password);

        if (!isVerified)
        {
            throw new UnauthorizedWebException(
                "Correo o contraseña incorrectos.");
        }

        var user = await _authService.GetAuthUserByIdentificadorAsync(
            identificador);

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                user.UsuarioId.ToString()
            ),
            new(
                ClaimTypes.Name,
                $"{user.Nombres} {user.Apellidos}"
            ),
            new(
                ClaimTypes.Email,
                user.Correo
            ),
            new(
                ClaimTypes.GivenName,
                user.Nombres
            ),
            new(
                ClaimTypes.Surname,
                user.Apellidos
            )
        };

        // Incorporar los roles del usuario.
        claims.AddRange(
            user.Roles.Select(rol =>
                new Claim(ClaimTypes.Role, rol)
            )
        );

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        await _cookieService.SignInAsync(principal);

        return user;
    }

    public Task LogoutAsync()
    {
        return _cookieService.SignOutAsync();
    }
}
