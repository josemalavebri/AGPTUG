namespace AGPTUG.Web.Controllers.View.GestionUsuarios;

[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class PerfilDocenteController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/GestionUsuarios/PerfilesDocentes/PerfilesDocentesPage.cshtml");
    }

    public IActionResult Crear()
    {
        return View("~/Views/GestionUsuarios/PerfilesDocentes/CrearPerfilDocentePage.cshtml");
    }

    public IActionResult Editar(int id)
    {
        if (id <= 0)
            return NotFound();

        ViewBag.PerfilDocenteId = id;

        return View("~/Views/GestionUsuarios/PerfilesDocentes/EditarPerfilDocentePage.cshtml");
    }
}
