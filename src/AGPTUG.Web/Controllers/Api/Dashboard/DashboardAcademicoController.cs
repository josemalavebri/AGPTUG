namespace AGPTUG.Web.Controllers.Api.Dashboard;

[PermisoModulo(Modulo.Dashboard)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class DashboardAcademicoController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IDashboardAcademicoService _dashboardAcademicoService;

    public DashboardAcademicoController(IDashboardAcademicoService dashboardService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _dashboardAcademicoService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardAcademico()
    {
        var dashboard = await _dashboardAcademicoService.GetDashboardAcademicoAsync(_authenticatedUser.Usuario);

        return Success(dashboard);
    }
}
