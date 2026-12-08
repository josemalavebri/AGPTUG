namespace AGPTUG.Web.Controllers.View;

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