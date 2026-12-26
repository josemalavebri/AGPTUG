namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class UsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/Usuarios/UsuariosPage.cshtml");
    }

    public IActionResult CrearUsuario()
    {
        return View("~/Views/GestionUsuarios/Usuarios/CrearUsuarioPage.cshtml");
    }

    public IActionResult EditarUsuario(int id)
    {
        ViewBag.UsuarioId = id;

        return View("~/Views/GestionUsuarios/Usuarios/EditarUsuarioPage.cshtml");
    }
}
