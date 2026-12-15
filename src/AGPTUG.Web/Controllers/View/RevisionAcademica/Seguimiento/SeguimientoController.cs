namespace AGPTUG.Web.Controllers.View.Revisiones;

public class SeguimientoController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Revisiones/Seguimiento/Index.cshtml");
    }
}