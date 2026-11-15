using System.Security.Claims;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AGPTUG.Web.Services.Auth;

public sealed class CookieAuthenticationService(
    IHttpContextAccessor httpContextAccessor)
    : ICookieAuthenticationService
{
    private readonly IHttpContextAccessor _httpContextAccessor =
        httpContextAccessor;

    public Task SignInAsync(ClaimsPrincipal principal)
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "No existe un contexto HTTP disponible.");

        var properties = new AuthenticationProperties
        {
            IsPersistent = true,
            AllowRefresh = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
        };

        return context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties);
    }

    public Task SignOutAsync()
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "No existe un contexto HTTP disponible.");

        return context.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }
}