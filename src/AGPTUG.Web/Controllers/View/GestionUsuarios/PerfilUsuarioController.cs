namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

[Authorize(Policy = AppPolicies.UsuarioAutenticado)]
public class PerfilUsuarioController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/PerfilUsuario/PerfilUsuarioPage.cshtml");
    }
}
