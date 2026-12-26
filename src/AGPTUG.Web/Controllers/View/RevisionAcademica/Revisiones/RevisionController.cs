namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Revisiones;

[Route("[controller]")]
[Authorize(Policy = AppPolicies.SoloRevisor)]
public class RevisionController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Revisiones/RevisionesPage.cshtml");
    }

    [HttpGet("Detalle/{asignacionId:int}")]
    public IActionResult Detalle(int asignacionId)
    {
        ViewBag.AsignacionId = asignacionId;

        return View("~/Views/RevisionAcademica/Revisiones/RevisionesDetallePage.cshtml");
    }
}
