namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Asignaciones)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class AsignacionesController : BaseApiController
{
    private readonly IAsignacionesService _asignacionService;

    public AsignacionesController(
        IAsignacionesService asignacionService)
    {
        _asignacionService = asignacionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] AsignacionQueryDto query)
    {
        var asignaciones = await _asignacionService.GetAllAsync(query);

        return Success(OrderList(asignaciones, query.Orden, asignacion => asignacion.FechaAsignacion, asignacion => asignacion.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var asignacion = await _asignacionService.GetByIdAsync(id);

        return Success(asignacion);
    }

    [HttpGet("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> GetByPropuesta(int propuestaId)
    {
        var asignacion =
            await _asignacionService.GetByPropuestaAsync(propuestaId);

        return Success(asignacion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        AsignacionCreateRequestDto request)
    {
        var asignacion = await _asignacionService.CreateAsync(request);

        return SuccessCreate(asignacion);
    }
}
