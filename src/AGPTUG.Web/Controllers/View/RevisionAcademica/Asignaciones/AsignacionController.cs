namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Asignaciones;

public class AsignacionController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Revisiones/Asignacion/Index.cshtml");
    }
}