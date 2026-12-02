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
    public async Task<IActionResult> GetAll()
    {
        var revisiones = await _revisionService.GetAllAsync();

        return Success(revisiones);
    }

    [HttpGet("{asignacionId:int}")]
    public async Task<IActionResult> GetByAsignacionId(int asignacionId)
    {
        var revision = await _revisionService
            .GetByAsignacionIdAsync(asignacionId);

        return Success(revision);
    }

    [HttpPut("{asignacionId:int}")]
    public async Task<IActionResult> Update(
        int asignacionId,
        RevisionUpdateRequestDto request)
    {
        await _revisionService.UpdateAsync(asignacionId, request);

        return SuccessNoContent();
    }
}
