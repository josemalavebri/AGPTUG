namespace AGPTUG.Web.Controllers.View.Dashboard;

public class DashboardController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Dashboard/DashboardPage.cshtml");
    }
}