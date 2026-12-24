namespace AGPTUG.Web.Controllers.View.GestionAcademica;

public class EstudianteController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Estudiantes/EstudiantesPage.cshtml");
    }
}
