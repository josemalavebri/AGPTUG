namespace AGPTUG.Web.Controllers.View.Usuarios;

[AllowAnonymous]
public class AccountController : BaseViewController
{
    [RedirectIfAuth]
    public IActionResult Index()
    {

        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

}