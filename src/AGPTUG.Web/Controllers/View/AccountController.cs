namespace AGPTUG.Web.Controllers.View;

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