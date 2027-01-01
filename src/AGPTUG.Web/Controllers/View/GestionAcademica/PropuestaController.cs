namespace AGPTUG.Web.Controllers.View.GestionAcademica;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class PropuestaController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Propuestas/PropuestasPage.cshtml");
    }

    public IActionResult CrearPropuesta()
    {
        return View("~/Views/GestionAcademica/Propuestas/CrearPropuestaPage.cshtml");
    }

    public IActionResult DetallePropuesta(int id)
    {
        ViewBag.PropuestaId = id;

        return View("~/Views/GestionAcademica/Propuestas/DetallePropuestaPage.cshtml");
    }

    public IActionResult EditarPropuesta(int id)
    {
        ViewBag.PropuestaId = id;

        return View("~/Views/GestionAcademica/Propuestas/EditarPropuestaPage.cshtml");
    }
}
