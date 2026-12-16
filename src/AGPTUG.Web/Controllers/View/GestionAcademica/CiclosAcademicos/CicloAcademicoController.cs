namespace AGPTUG.Web.Controllers.View.GestionAcademica.CiclosAcademicos;

public class CicloAcademicoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/CiclosAcademicos/Index.cshtml");
    }
}
