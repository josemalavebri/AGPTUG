namespace AGPTUG.Web.Controllers.View.GestionInvestigacion;

public class AreaConocimientoController : BaseViewController
{
    public IActionResult Index()
    {
        return View(
            "~/Views/GestionInvestigacion/AreasConocimiento/AreasConocimientoPage.cshtml");
    }
}
