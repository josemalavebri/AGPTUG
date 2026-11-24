namespace AGPTUG.Web.Controllers.View;

[AllowAnonymous]
public sealed class ErrorController : BaseViewController
{
    [HttpGet("Error/{statusCode:int}")]
    public IActionResult Index(int statusCode)
    {
        if (statusCode == StatusCodes.Status404NotFound)
        {
            var reExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            ViewBag.OriginalPath = reExecuteFeature?.OriginalPath ?? "Recurso solicitado";

            Response.StatusCode = StatusCodes.Status404NotFound;

            return View("NotFound");
        }

        Response.StatusCode = statusCode;

        return View(statusCode);
    }
}
