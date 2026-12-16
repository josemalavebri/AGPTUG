namespace AGPTUG.Web.Controllers.View.GestionAcademica.Pilotos;

public class PilotoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Pilotos/Index.cshtml");
    }
}
