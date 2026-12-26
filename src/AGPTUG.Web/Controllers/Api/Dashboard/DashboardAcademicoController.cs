namespace AGPTUG.Web.Controllers.Api.Dashboard;

[PermisoModulo(Modulo.Dashboard)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class DashboardAcademicoController : BaseApiController
{
    private readonly IDashboardAcademicoService _dashboardAcademicoService;

    public DashboardAcademicoController(IDashboardAcademicoService dashboardService)
    {
        _dashboardAcademicoService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardAcademico()
    {
        var dashboard = await _dashboardAcademicoService.GetDashboardAcademicoAsync();

        return Success(dashboard);
    }
}
