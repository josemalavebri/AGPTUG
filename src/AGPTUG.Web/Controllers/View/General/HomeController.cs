namespace AGPTUG.Web.Controllers.View.General;

[Authorize]
public class HomeController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/General/Home/Index.cshtml");
    }

    public IActionResult Privacy()
    {
        return View("~/Views/General/Home/Privacy.cshtml");
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(
            "~/Views/Shared/Error.cshtml",
            new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
    }
}