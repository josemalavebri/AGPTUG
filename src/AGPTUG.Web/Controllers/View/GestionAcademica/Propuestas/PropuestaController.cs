namespace AGPTUG.Web.Controllers.View.Propuestas;

public class PropuestaController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Propuestas/Propuesta/Index.cshtml");
    }

    public IActionResult CrearPropuesta()
    {
        return View("~/Views/Propuestas/Propuesta/CrearPropuesta.cshtml");
    }
}