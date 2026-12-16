namespace AGPTUG.Web.Controllers.View.GestionAcademica.Usuarios;

public class UsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Usuarios/Index.cshtml");
    }

    public IActionResult CrearUsuario()
    {
        return View("~/Views/GestionAcademica/Usuarios/CrearUsuario.cshtml");
    }

    public IActionResult EditarUsuario(int id)
    {
        ViewBag.UsuarioId = id;

        return View("~/Views/GestionAcademica/Usuarios/EditarUsuario.cshtml");
    }
}
