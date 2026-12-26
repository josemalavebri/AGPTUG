namespace AGPTUG.Web.Controllers.View.GestionAcademica;

[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class PilotoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Pilotos/PilotosPage.cshtml");
    }
}
