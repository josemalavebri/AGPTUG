namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Seguimiento;

public class SeguimientoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Seguimiento/SeguimientoPage.cshtml");
    }
}
