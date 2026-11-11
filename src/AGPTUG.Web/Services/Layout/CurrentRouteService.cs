using AGPTUG.Web.Services.Context;

namespace AGPTUG.Web.Services.Layout;

public sealed class CurrentRouteService : ICurrentRouteService
{
    private readonly ICurrentHttpContext _currentHttpContext;

    public CurrentRouteService(
        ICurrentHttpContext currentHttpContext)
    {
        _currentHttpContext = currentHttpContext;
    }

    public string GetController()
    {
        return _currentHttpContext.HttpContext?
            .GetRouteValue("controller")?
            .ToString()
            ?? string.Empty;
    }

    public string GetAction()
    {
        return _currentHttpContext.HttpContext?
            .GetRouteValue("action")?
            .ToString()
            ?? string.Empty;
    }
}