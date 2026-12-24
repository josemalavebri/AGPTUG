namespace AGPTUG.Web.Controllers.View.Auth;

[AllowAnonymous]
public class AuthController : BaseViewController
{
    [RedirectIfAuth]
    public IActionResult Index()
    {
        return View("~/Views/Auth/AuthPage.cshtml");
    }

    public IActionResult AccessDenied()
    {
        return View("~/Views/Auth/AccessDeniedPage.cshtml");
    }
}