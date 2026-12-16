namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Revisiones;

[Route("[controller]")]
public class RevisionController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Revisiones/Index.cshtml");
    }

    [HttpGet("Detalle/{asignacionId:int}")]
    public IActionResult Detalle(int asignacionId)
    {
        ViewBag.AsignacionId = asignacionId;

        return View("~/Views/RevisionAcademica/Revisiones/Detalle.cshtml");
    }
}
