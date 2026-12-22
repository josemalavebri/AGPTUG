namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

public class UsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/Usuarios/Index.cshtml");
    }

    public IActionResult CrearUsuario()
    {
        return View("~/Views/GestionUsuarios/Usuarios/CrearUsuario.cshtml");
    }

    public IActionResult EditarUsuario(int id)
    {
        ViewBag.UsuarioId = id;

        return View("~/Views/GestionUsuarios/Usuarios/EditarUsuario.cshtml");
    }
}
