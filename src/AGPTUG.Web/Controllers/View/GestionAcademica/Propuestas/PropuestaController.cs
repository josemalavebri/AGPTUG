namespace AGPTUG.Web.Controllers.View.GestionAcademica.Propuestas;

public class PropuestaController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Propuestas/Index.cshtml");
    }

    public IActionResult CrearPropuesta()
    {
        return View("~/Views/GestionAcademica/Propuestas/CrearPropuesta.cshtml");
    }
}
