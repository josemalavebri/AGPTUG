namespace AGPTUG.Web.Controllers.View.Propuestas;

public class PilotoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Propuestas/Piloto/Index.cshtml");
    }
}