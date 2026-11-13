using AGPTUG.Web.Services.Context;
using System.Security.Claims;

namespace AGPTUG.Web.Security;

public sealed class CurrentPrincipal : ICurrentPrincipal
{
    private readonly ICurrentHttpContext _currentHttpContext;

    public CurrentPrincipal(
        ICurrentHttpContext currentHttpContext)
    {
        _currentHttpContext = currentHttpContext;
    }

    public ClaimsPrincipal User =>
        _currentHttpContext.HttpContext?.User
        ?? new ClaimsPrincipal();
}