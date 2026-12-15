namespace AGPTUG.Web.Controllers.View.GestionAcademica.Usuarios;

public class UsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Usuarios/Usuario/Index.cshtml");
    }

    public IActionResult CrearUsuario()
    {
        return View("~/Views/Usuarios/Usuario/CrearUsuario.cshtml");
    }

    public IActionResult EditarUsuario(int id)
    {
        ViewBag.UsuarioId = id;

        return View("~/Views/Usuarios/Usuario/EditarUsuario.cshtml");
    }
}