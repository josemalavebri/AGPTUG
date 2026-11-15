namespace AGPTUG.Web.Services.Context;

public interface ICurrentHttpContext
{
    HttpContext? HttpContext { get; }
}