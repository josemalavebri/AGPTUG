namespace AGPTUG.Web.Controllers.View.Revisiones;

[Route("[controller]")]
public class RevisionController : BaseViewController
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("Detalle/{asignacionId:int}")]
    public IActionResult Detalle(int asignacionId)
    {
        ViewBag.AsignacionId = asignacionId;

        return View();
    }

}