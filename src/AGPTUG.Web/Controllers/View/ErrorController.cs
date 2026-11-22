
namespace AGPTUG.Web.Controllers.View;

[AllowAnonymous]
public class ErrorController : BaseViewController
{
    // Excepciones no controladas
    [HttpGet("Error")]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;

        return View("Error");
    }

    // Errores HTTP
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
            var reExecuteFeature =
                HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            ViewBag.OriginalPath =
                reExecuteFeature?.OriginalPath ?? "Recurso solicitado";

            Response.StatusCode = 404;

            return View("NotFound");
        }

        Response.StatusCode = statusCode;

        return View(statusCode);
    }
}
