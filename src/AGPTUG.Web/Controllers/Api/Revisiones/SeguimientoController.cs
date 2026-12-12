namespace AGPTUG.Web.Controllers.Api.Revisiones;

[Authorize]
public class SeguimientoController : BaseApiController
{
    private readonly ISeguimientoService _SeguimientoService;

    public SeguimientoController(ISeguimientoService dashboardService)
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