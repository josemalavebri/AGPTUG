namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Seguimiento;

[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class SeguimientoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Seguimiento/SeguimientoPage.cshtml");
    }
}
