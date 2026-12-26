namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Seguimiento)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class SeguimientosController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly ISeguimientosService _SeguimientoService;

    public SeguimientosController(ISeguimientosService dashboardService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _SeguimientoService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSeguimiento()
    {
        var dashboard = await _SeguimientoService.GetSeguimientoAsync(_authenticatedUser.Usuario);

        return Success(dashboard);
    }
}
