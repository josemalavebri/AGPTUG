namespace AGPTUG.Web.Controllers.View.Herramientas.Similitud;

public class SimilitudController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Herramientas/Similitud/SimilitudPage.cshtml");
    }
}
