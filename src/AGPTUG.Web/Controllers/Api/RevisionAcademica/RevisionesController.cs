
namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Revisiones)]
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

    private int? PropietarioRequeridoId
    {
        get
        {
            var usuario = _authenticatedUser.Usuario;
            return usuario.Roles.Contains(Role.Dev) ? null : usuario.Id;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] RevisionQueryDto query)
    {
        var revisiones = await _revisionService.GetAllAsync(
            query, PropietarioRequeridoId);

        return Success(OrderList(revisiones, query.Orden, revision => revision.Fecha, revision => revision.Id));
    }

    [HttpGet("usuarios")]
    public async Task<IActionResult> GetAllUsuariosRevisiones(
        [FromQuery] EOrderDirection orden = EOrderDirection.Desc)
    {
        var revisiones = await _revisionService
            .GetAllByUsuarioAsync(_authenticatedUser.Usuario.Id);

        return Success(OrderList(revisiones, orden, revision => revision.FechaAsignacion, revision => revision.Id));
    }

    [HttpGet("asignaciones/{asignacionId:int}/detalle")]
    public async Task<IActionResult> GetDetailByAsignacion(int asignacionId)
    {
        var detalle = await _revisionService
            .GetDetailByAsignacionAsync(asignacionId, PropietarioRequeridoId);

        if (detalle is null)
            return NotFound();

        return Success(detalle);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var revision = await _revisionService.GetByIdAsync(
            id, PropietarioRequeridoId);

        return Success(revision);
    }

    [HttpPost("asignaciones/{asignacionId:int}")]
    public async Task<IActionResult> Create(
        int asignacionId,
        [FromBody] RevisionCreateRequestDto request)
    {
        var revision = await _revisionService.CreateAsync(
            asignacionId,
            request,
            PropietarioRequeridoId);

        return SuccessCreate(revision);
    }

    [HttpPost("asignaciones/{asignacionId:int}/solicitar-cambio-revisor")]
    [PermisoAccion(Accion.SolicitarCambioRevisor)]
    public async Task<IActionResult> RequestReviewerChange(
        int asignacionId,
        [FromBody] RevisionCreateRequestDto request)
    {
        var revision = await _revisionService.RequestReviewerChangeAsync(
            asignacionId,
            request,
            PropietarioRequeridoId);

        return SuccessCreate(revision);
    }

    [HttpGet("{revisionId:int}/observaciones")]
    public async Task<IActionResult> GetObservaciones(int revisionId)
    {
        var observaciones =
            await _revisionService.GetObservacionesAsync(
                revisionId, PropietarioRequeridoId);

        return Success(observaciones);
    }

    [HttpPost("observaciones")]
    [PermisoAccion(Accion.AgregarObservacion)]
    public async Task<IActionResult> CreateObservacion(
        [FromBody] ObservacionCreateRequestDto request)
    {
        var observacion =
            await _revisionService.CreateObservacionAsync(
                request, PropietarioRequeridoId);

        return SuccessCreate(observacion);
    }
}
