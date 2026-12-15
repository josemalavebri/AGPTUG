namespace AGPTUG.Web.Controllers.View.GestionAcademica.Pilotos;

public class PilotoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Propuestas/Piloto/Index.cshtml");
    }
}