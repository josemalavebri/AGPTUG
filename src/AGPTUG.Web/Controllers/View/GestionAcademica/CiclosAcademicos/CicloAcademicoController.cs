namespace AGPTUG.Web.Controllers.View.Academico;

public class CicloAcademicoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Academico/CicloAcademico/Index.cshtml");
    }
}