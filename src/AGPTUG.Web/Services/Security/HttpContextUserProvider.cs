namespace AGPTUG.Web.Services.Security;

public sealed class HttpContextUserProvider : IHttpContextUserProvider
{
    private readonly ICurrentHttpContext _currentHttpContext;

    public HttpContextUserProvider(
        ICurrentHttpContext currentHttpContext)
    {
        _currentHttpContext = currentHttpContext;
    }

    private ClaimsPrincipal User => _currentHttpContext.User ?? new ClaimsPrincipal();

    public string? GetClaim(string claimType) => User.FindFirstValue(claimType);

    public IReadOnlyList<string> GetClaims(string claimType) =>
        User.FindAll(claimType).Select(claim => claim.Value).ToArray();

    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;

    public string? Name => User.Identity?.Name;
}
