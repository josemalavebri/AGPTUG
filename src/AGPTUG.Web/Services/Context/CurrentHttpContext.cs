using Microsoft.AspNetCore.Http;

namespace AGPTUG.Web.Services.Context;

public sealed class CurrentHttpContext : ICurrentHttpContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentHttpContext(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public HttpContext? HttpContext =>
        _httpContextAccessor.HttpContext;
}