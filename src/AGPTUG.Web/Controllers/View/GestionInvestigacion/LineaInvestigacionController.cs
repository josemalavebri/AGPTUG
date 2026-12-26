namespace AGPTUG.Web.Controllers.View.GestionInvestigacion;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class LineaInvestigacionController : BaseViewController
{
    public IActionResult Index()
    {
        return View(
            "~/Views/GestionInvestigacion/LineasInvestigacion/LineasInvestigacionPage.cshtml");
    }
}
