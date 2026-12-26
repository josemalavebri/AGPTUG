namespace AGPTUG.Web.Controllers.View.Dashboard;

[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class DashboardController : BaseViewController
{
    public IActionResult Index()
    {
        return View("~/Views/Dashboard/DashboardPage.cshtml");
    }
}