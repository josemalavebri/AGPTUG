namespace AGPTUG.Web.Controllers.View.GestionAcademica.CiclosAcademicos;

public class CicloAcademicoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Academico/CicloAcademico/Index.cshtml");
    }
}