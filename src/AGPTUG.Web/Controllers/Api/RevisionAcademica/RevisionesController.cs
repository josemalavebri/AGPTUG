
namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[Authorize(Policy = AppPolicies.SoloRevisor)]
public class RevisionesController : BaseApiController
{
    private readonly IRevisionesService _revisionService;
    private readonly IAuthenticatedUser _authenticatedUser;

    public RevisionesController(
        IRevisionesService revisionService,
        IAuthenticatedUser authenticatedUser)
    {
        _revisionService = revisionService;
        _authenticatedUser = authenticatedUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] RevisionQueryDto query)
    {
        var revisiones = await _revisionService.GetAllAsync(query);

        return Success(revisiones);
    }

    [HttpGet("usuarios")]
    public async Task<IActionResult> GetAllUsuariosRevisiones()
    {
        var usuarioId = _authenticatedUser.IdUsuario;

        var revisiones = await _revisionService
            .GetAllByUsuarioAsync(usuarioId);

        return Success(revisiones);
    }

    [HttpGet("asignaciones/{asignacionId:int}/detalle")]
    public async Task<IActionResult> GetDetailByAsignacion(int asignacionId)
    {
        var detalle = await _revisionService
            .GetDetailByAsignacionAsync(asignacionId);

        if (detalle is null)
            return NotFound();

        return Success(detalle);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var revision = await _revisionService.GetByIdAsync(id);

        return Success(revision);
    }

    [HttpPost("asignaciones/{asignacionId:int}")]
    public async Task<IActionResult> Create(
        int asignacionId,
        [FromBody] RevisionCreateRequestDto request)
    {
        var revision = await _revisionService.CreateAsync(
            asignacionId,
            request);

        return SuccessCreate(revision);
    }

    [HttpPost("asignaciones/{asignacionId:int}/solicitar-cambio-revisor")]
    public async Task<IActionResult> RequestReviewerChange(
        int asignacionId,
        [FromBody] RevisionCreateRequestDto request)
    {
        var revision = await _revisionService.RequestReviewerChangeAsync(
            asignacionId,
            request);

        return SuccessCreate(revision);
    }

    [HttpGet("{revisionId:int}/observaciones")]
    public async Task<IActionResult> GetObservaciones(int revisionId)
    {
        var observaciones =
            await _revisionService.GetObservacionesAsync(revisionId);

        return Success(observaciones);
    }

    [HttpPost("observaciones")]
    public async Task<IActionResult> CreateObservacion(
        [FromBody] ObservacionCreateRequestDto request)
    {
        var observacion =
            await _revisionService.CreateObservacionAsync(request);

        return SuccessCreate(observacion);
    }
}
