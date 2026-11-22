namespace AGPTUG.Web.Services.Layout;

public sealed class CurrentRouteService : ICurrentRouteService
{
    private readonly ICurrentHttpContext _currentHttpContext;

    public CurrentRouteService(
        ICurrentHttpContext currentHttpContext)
    {
        _currentHttpContext = currentHttpContext;
    }

    public string GetController() =>
        _currentHttpContext.GetRouteValue("controller");

    public string GetAction() =>
        _currentHttpContext.GetRouteValue("action");
}