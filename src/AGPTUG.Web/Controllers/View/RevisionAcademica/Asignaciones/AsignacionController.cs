namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Asignaciones;

public class AsignacionController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Asignaciones/index.cshtml");
    }
    
    public IActionResult Asignar()
    {
        return View("~/Views/RevisionAcademica/Asignaciones/Asignar.cshtml");
    }
}
