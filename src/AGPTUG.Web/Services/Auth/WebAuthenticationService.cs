/* using AGPTUG.Business.Interfaces;
using AGPTUG.Models.Auth;
using AGPTUG.Web.Interfaces;

namespace AGPTUG.Web.Services;

public sealed class WebAuthenticationService(
    IAuthService authService,
    ICookieAuthenticationService cookieService) : IWebAuthenticationService
{
    private readonly IAuthService _authService = authService;
    private readonly ICookieAuthenticationService _cookieService = cookieService;

    public async Task<AuthUserDto> LoginAsync(AuthUserRequestDto dto)
    {
        var user = await _authService.LoginAsync(dto);

        await _cookieService.SignInAsync(user);

        return user;
    }

    public Task LogoutAsync()
    {
        return _cookieService.SignOutAsync();
    }
} */