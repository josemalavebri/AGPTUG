
namespace AGPTUG.Web.Services.Auth;

public sealed class CookieAuthenticationService(
    IHttpContextAccessor httpContextAccessor,
    IConfiguration configuration) : ICookieAuthenticationService
{
    private const string CookieName = "AGPTUG.AccessToken";

    private readonly IHttpContextAccessor _httpContextAccessor =
        httpContextAccessor;

    private readonly IConfiguration _configuration = configuration;

    public Task SignInAsync(string token)
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "No existe un contexto HTTP disponible.");

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddMinutes(30),
            IsEssential = true
        };

        // Solo configurar Domain en producción.
        var cookieDomain = _configuration["Authentication:CookieDomain"];

        if (!string.IsNullOrWhiteSpace(cookieDomain))
        {
            cookieOptions.Domain = cookieDomain;
        }

        context.Response.Cookies.Append(
            CookieName,
            token,
            cookieOptions);

        return Task.CompletedTask;
    }

    public Task SignOutAsync()
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "No existe un contexto HTTP disponible.");

        context.Response.Cookies.Delete(
            CookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Domain = _configuration["Authentication:CookieDomain"],
                Path = "/"
            });

        return Task.CompletedTask;
    }
    
}
