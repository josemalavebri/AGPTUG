namespace AGPTUG.Web.Controllers.View.GestionAcademica;

public class PilotoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Pilotos/PilotosPage.cshtml");
    }
}
