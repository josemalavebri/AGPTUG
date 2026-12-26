namespace AGPTUG.Web.Controllers.View.GestionInvestigacion;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class AreaConocimientoController : BaseViewController
{
    public IActionResult Index()
    {
        return View(
            "~/Views/GestionInvestigacion/AreasConocimiento/AreasConocimientoPage.cshtml");
    }
}
