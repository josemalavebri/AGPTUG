
using AGPTUG.Models.Auth;
using AGPTUG.Web.Interfaces;

namespace AGPTUG.Web.Services.Auth;

public sealed class WebAuthenticationService(
    IAuthService authService,
    ICookieAuthenticationService cookieService)
    : IWebAuthenticationService
{
    private readonly IAuthService _authService = authService;
    private readonly ICookieAuthenticationService _cookieService =
        cookieService;

    public async Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto)
    {
        var response = await _authService.LoginAsync(dto);

        await _cookieService.SignInAsync(response.Token);

        return response.Data;
    }

    public Task LogoutAsync()
    {
        return _cookieService.SignOutAsync();
    }
}
