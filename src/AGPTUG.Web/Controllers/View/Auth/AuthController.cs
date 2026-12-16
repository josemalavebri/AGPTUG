namespace AGPTUG.Web.Controllers.View.Auth;

[AllowAnonymous]
public class AuthController : BaseViewController
{
    [RedirectIfAuth]
    public IActionResult Index()
    {
        return View("~/Views/Auth/Index.cshtml");
    }

    public IActionResult AccessDenied()
    {
        return View("~/Views/Auth/AccessDenied.cshtml");
    }
}