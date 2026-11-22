namespace AGPTUG.Web.Services.Auth;

public sealed class CookieAuthenticationService(
    ICurrentHttpContext currentHttpContext)
    : ICookieAuthenticationService
{
    private readonly ICurrentHttpContext _currentHttpContext =
        currentHttpContext;

    public Task SignInAsync(ClaimsPrincipal principal)
    {
        var properties = new AuthenticationProperties
        {
            IsPersistent = true,
            AllowRefresh = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
        };

        return _currentHttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties);
    }

    public Task SignOutAsync()
    {
        return _currentHttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }
}