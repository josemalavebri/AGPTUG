namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

[Authorize]
public class PerfilDocenteController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/PerfilesDocentes/Index.cshtml");
    }

    public IActionResult Crear()
    {
        return View("~/Views/GestionUsuarios/PerfilesDocentes/CrearPerfilDocente.cshtml");
    }

    public IActionResult Editar(int id)
    {
        if (id <= 0)
            return NotFound();

        ViewBag.PerfilDocenteId = id;

        return View("~/Views/GestionUsuarios/PerfilesDocentes/EditarPerfilDocente.cshtml");
    }
}
