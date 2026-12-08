namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class RevisionesController : BaseApiController
{
    private readonly IRevisionService _revisionService;

    public RevisionesController(IRevisionService revisionService)
    {
        _revisionService = revisionService;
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
        var usuarioId = 4;

        var revisiones = await _revisionService
            .GetAllByUsuarioAsync(usuarioId);

        return Success(revisiones);
    }

    [HttpGet("asignaciones/{asignacionId:int}/detalle")]
    public async Task<IActionResult> GetDetailByAsignacion(int asignacionId)
    {
        var detalle = await _revisionService.GetDetailByAsignacionAsync(
            asignacionId);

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

    [HttpPost]
    public async Task<IActionResult> Create(
        RevisionCreateRequestDto request)
    {
        var revision = await _revisionService.CreateAsync(request);

        return SuccessCreate(revision);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        RevisionUpdateRequestDto request)
    {
        await _revisionService.UpdateAsync(id, request);

        return SuccessNoContent();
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
        ObservacionCreateRequestDto request)
    {
        var observacion =
            await _revisionService.CreateObservacionAsync(request);

        return SuccessCreate(observacion);
    }
}
