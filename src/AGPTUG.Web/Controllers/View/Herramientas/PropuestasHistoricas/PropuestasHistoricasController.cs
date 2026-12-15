namespace AGPTUG.Web.Controllers.View.Propuestas;

public class PropuestasHistoricasController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Propuestas/PropuestasHistoricas/Index.cshtml");
    }
}