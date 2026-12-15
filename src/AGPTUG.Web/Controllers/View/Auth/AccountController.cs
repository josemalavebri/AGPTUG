namespace AGPTUG.Web.Controllers.View.Auth;

[AllowAnonymous]
public class AccountController : BaseViewController
{
    [RedirectIfAuth]
    public IActionResult Index()
    {
        return View("~/Views/Usuarios/Account/Index.cshtml");
    }

    public IActionResult AccessDenied()
    {
        return View("~/Views/Usuarios/Account/AccessDenied.cshtml");
    }
}