namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Revisores;

[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class RevisorController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Revisores/RevisoresPage.cshtml");
    }
}
