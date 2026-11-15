namespace AGPTUG.Web.Controllers.View.Sesion;

[AllowAnonymous]
public class AccountController : BaseViewController
{
    [HttpGet]
    [RedirectIfAuthAttributeFilter]
    public IActionResult Login()
    {
        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

}