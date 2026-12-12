namespace AGPTUG.Web.Controllers.View.Usuarios;

public class UsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult CrearUsuario()
    {
        return View();
    }

    public IActionResult EditarUsuario(int id)
    {
        ViewBag.UsuarioId = id;
        return View();
    }
}
