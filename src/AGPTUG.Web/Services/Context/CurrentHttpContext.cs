namespace AGPTUG.Web.Services.Context;

public sealed class CurrentHttpContext : ICurrentHttpContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentHttpContext(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpContext Context =>
        _httpContextAccessor.HttpContext
        ?? throw new InfrastructureWebException(
            "No existe un contexto HTTP disponible.");

    public ClaimsPrincipal? User =>
        _httpContextAccessor.HttpContext?.User;

    public string GetRouteValue(string key)
    {
        return _httpContextAccessor.HttpContext?
            .GetRouteValue(key)?
            .ToString()
            ?? string.Empty;
    }

    public Task SignInAsync(
        string scheme,
        ClaimsPrincipal principal,
        AuthenticationProperties properties)
    {
        return Context.SignInAsync(scheme, principal, properties);
    }

    public Task SignOutAsync(string scheme)
    {
        return Context.SignOutAsync(scheme);
    }
}