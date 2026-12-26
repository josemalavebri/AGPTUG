namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Asignaciones;

[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class AsignacionController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Asignaciones/AsignacionesPage.cshtml");
    }
    
    public IActionResult Asignar()
    {
        return View("~/Views/RevisionAcademica/Asignaciones/AsignarRevisorPage.cshtml");
    }
}
