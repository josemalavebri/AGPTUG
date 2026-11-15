using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AGPTUG.Web.Controllers.Base;
using AGPTUG.Web.Infra.Filters;

namespace AGPTUG.Web.Controllers.Sesion;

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