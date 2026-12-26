namespace AGPTUG.Web.Controllers.View.GestionAcademica;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class EstudianteController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Estudiantes/EstudiantesPage.cshtml");
    }
}
