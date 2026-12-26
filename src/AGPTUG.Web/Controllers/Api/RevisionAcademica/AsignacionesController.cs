namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Asignaciones)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class AsignacionesController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IAsignacionesService _asignacionService;

    public AsignacionesController(
        IAsignacionesService asignacionService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _asignacionService = asignacionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] AsignacionQueryDto query)
    {
        var asignaciones = await _asignacionService.GetAllAsync(_authenticatedUser.Usuario, query);

        return Success(asignaciones);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var asignacion = await _asignacionService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(asignacion);
    }

    [HttpGet("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> GetByPropuesta(int propuestaId)
    {
        var asignacion =
            await _asignacionService.GetByPropuestaAsync(_authenticatedUser.Usuario, propuestaId);

        return Success(asignacion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        AsignacionCreateRequestDto request)
    {
        var asignacion = await _asignacionService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessCreate(asignacion);
    }
}
