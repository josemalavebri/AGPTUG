namespace AGPTUG.Web.Controllers.View.GestionInvestigacion;

public class LineaInvestigacionController : BaseViewController
{
    public IActionResult Index()
    {
        return View(
            "~/Views/GestionInvestigacion/LineasInvestigacion/LineasInvestigacionPage.cshtml");
    }
}
