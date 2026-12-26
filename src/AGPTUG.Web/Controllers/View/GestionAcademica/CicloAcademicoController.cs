namespace AGPTUG.Web.Controllers.View.GestionAcademica;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class CicloAcademicoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/CiclosAcademicos/CiclosAcademicosPage.cshtml");
    }
}
