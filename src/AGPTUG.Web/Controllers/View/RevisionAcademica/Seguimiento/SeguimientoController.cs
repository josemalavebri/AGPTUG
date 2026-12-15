namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Seguimiento;

public class SeguimientoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Revisiones/Seguimiento/Index.cshtml");
    }
}