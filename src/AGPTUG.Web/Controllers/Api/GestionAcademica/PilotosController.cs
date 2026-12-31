namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.Pilotos)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class PilotosController : BaseApiController
{
    private readonly IPilotosService _pilotoService;

    public PilotosController(IPilotosService pilotoService)
    {
        _pilotoService = pilotoService;
    }

    [HttpGet("coordinacion")]
    public async Task<IActionResult> GetAll([FromQuery] PilotoQueryDto query)
    {
        var pilotos = await _pilotoService.GetAllAsync(query);
        return Success(OrderList(pilotos, query.Orden, piloto => piloto.FechaCreacion, piloto => piloto.Id));
    }

    [HttpGet("coordinacion/{id:int}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var piloto = await _pilotoService.GetDetailAsync(id);
        return Success(piloto);
    }

}
