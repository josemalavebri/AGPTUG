namespace AGPTUG.Web.Controllers.View.GestionAcademica.Estudiantes;

public class EstudianteController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/Estudiantes/Index.cshtml");
    }
}
