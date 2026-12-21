namespace AGPTUG.Web.Controllers.View.GestionAcademica;

public class PerfilUsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/PerfilUsuario/Index.cshtml");
    }
}
