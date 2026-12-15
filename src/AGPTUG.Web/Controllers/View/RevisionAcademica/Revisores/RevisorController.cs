namespace AGPTUG.Web.Controllers.View.Revisiones;

public class RevisorController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Revisiones/Revisor/Index.cshtml");
    }
}