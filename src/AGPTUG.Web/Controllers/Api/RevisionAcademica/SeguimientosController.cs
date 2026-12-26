namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Seguimiento)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class SeguimientosController : BaseApiController
{
    private readonly ISeguimientosService _SeguimientoService;

    public SeguimientosController(ISeguimientosService dashboardService)
    {
        _SeguimientoService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSeguimiento()
    {
        var dashboard = await _SeguimientoService.GetSeguimientoAsync();

        return Success(dashboard);
    }
}
