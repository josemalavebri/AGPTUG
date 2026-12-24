namespace AGPTUG.Web.Controllers.View.GestionAcademica;

public class CicloAcademicoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/CiclosAcademicos/CiclosAcademicosPage.cshtml");
    }
}
