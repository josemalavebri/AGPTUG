using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AGPTUG.Web.Controllers.Base;

namespace AGPTUG.Web.Controllers.Sesion;

[AllowAnonymous]
public class ErrorController : BaseViewController
{
    [HttpGet("Error/{statusCode:int}")]
    public IActionResult Index(int statusCode)
    {
        if (HttpContext.Request.Path.StartsWithSegments("/api") ||
            Request.Headers["Accept"].ToString().Contains("application/json"))
        {
            return StatusCode(statusCode);
        }

        if (statusCode == 404)
        {
            var reExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            ViewBag.OriginalPath = reExecuteFeature?.OriginalPath ?? "recurso solicitado";

            Response.StatusCode = 404;
            return View("NotFound");
        }

        Response.StatusCode = statusCode;
        return View(statusCode);
    }
}