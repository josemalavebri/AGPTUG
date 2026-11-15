
using System.Security.Claims;
using AGPTUG.Models.Auth;
using AGPTUG.Web.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AGPTUG.Web.Services.Auth;

public sealed class WebAuthenticationService(
    IAuthService authService,
    ICookieAuthenticationService cookieService)
    : IWebAuthenticationService
{
    private readonly IAuthService _authService = authService;
    private readonly ICookieAuthenticationService _cookieService = cookieService;

    public async Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto)
    {
        var user = await _authService.LoginAsync(dto);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
            new(ClaimTypes.Name, user.Nombre),
            new(ClaimTypes.Email, user.Correo),
            new(ClaimTypes.Surname, user.Apellido)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await _cookieService.SignInAsync(principal);

        return user;
    }

    public Task LogoutAsync()
    {
        return _cookieService.SignOutAsync();
    }
}
