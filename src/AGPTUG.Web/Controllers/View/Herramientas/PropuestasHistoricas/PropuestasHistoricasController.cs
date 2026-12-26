namespace AGPTUG.Web.Controllers.View.Herramientas.PropuestasHistoricas;

[Authorize(Policy = AppPolicies.UsuarioAutenticado)]
public class PropuestasHistoricasController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Herramientas/PropuestasHistoricas/PropuestasHistoricasPage.cshtml");
    }
}
