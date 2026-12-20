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

    public IActionResult EditarPropuesta(int id)
    {
        ViewBag.PropuestaId = id;

        return View("~/Views/GestionAcademica/Propuestas/EditarPropuesta.cshtml");
    }
}