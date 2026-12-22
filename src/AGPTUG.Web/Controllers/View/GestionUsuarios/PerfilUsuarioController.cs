namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

public class PerfilUsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/PerfilUsuario/Index.cshtml");
    }
}
