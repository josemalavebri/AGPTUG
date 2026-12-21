namespace AGPTUG.Web.Controllers.View.GestionAcademica;

[Authorize]
public class PerfilDocenteController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/GestionAcademica/PerfilesDocentes/Index.cshtml");
    }

    public IActionResult Crear()
    {
        return View("~/Views/GestionAcademica/PerfilesDocentes/CrearPerfilDocente.cshtml");
    }

    public IActionResult Editar(int id)
    {
        if (id <= 0)
            return NotFound();

        ViewBag.PerfilDocenteId = id;

        return View("~/Views/GestionAcademica/PerfilesDocentes/EditarPerfilDocente.cshtml");
    }
}
