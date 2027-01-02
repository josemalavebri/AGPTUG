namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class UsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/Usuarios/UsuariosPage.cshtml");
    }

    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public IActionResult CrearUsuario()
    {
        return View("~/Views/GestionUsuarios/Usuarios/CrearUsuarioPage.cshtml");
    }

    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public IActionResult EditarUsuario(int id)
    {
        ViewBag.UsuarioId = id;

        return View("~/Views/GestionUsuarios/Usuarios/EditarUsuarioPage.cshtml");
    }
}
