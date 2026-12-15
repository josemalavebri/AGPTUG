namespace AGPTUG.Web.Controllers.View.General;

public class TesisController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/General/Tesis/Index.cshtml");
    }
}