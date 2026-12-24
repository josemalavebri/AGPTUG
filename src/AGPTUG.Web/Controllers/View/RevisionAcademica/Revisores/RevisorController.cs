namespace AGPTUG.Web.Controllers.View.RevisionAcademica.Revisores;

public class RevisorController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/RevisionAcademica/Revisores/RevisoresPage.cshtml");
    }
}
