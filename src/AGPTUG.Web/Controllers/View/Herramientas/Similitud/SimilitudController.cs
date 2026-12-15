namespace AGPTUG.Web.Controllers.View.Propuestas;

public class SimilitudController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Propuestas/Similitud/Index.cshtml");
    }
}