namespace AGPTUG.Web.Controllers.View.Revisiones;

public class AsignacionController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Revisiones/Asignacion/Index.cshtml");
    }
}