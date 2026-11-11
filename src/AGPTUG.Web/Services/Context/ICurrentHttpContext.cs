using Microsoft.AspNetCore.Http;

namespace AGPTUG.Web.Services.Context;

public interface ICurrentHttpContext
{
    HttpContext? HttpContext { get; }
}