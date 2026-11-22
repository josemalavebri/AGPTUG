using AGPTUG.Web.Services.Security.Provider;

public sealed class HttpContextUserProvider : IHttpContextUserProvider
{
    private readonly ICurrentHttpContext _currentHttpContext;

    public HttpContextUserProvider(
        ICurrentHttpContext currentHttpContext)
    {
        _currentHttpContext = currentHttpContext;
    }

    private ClaimsPrincipal User =>
        _currentHttpContext.User ?? new ClaimsPrincipal();

    public string? GetClaim(string claimType) =>
        User.FindFirstValue(claimType);

    public bool IsAuthenticated =>
        User.Identity?.IsAuthenticated == true;

    public string? Name =>
        User.Identity?.Name;
}