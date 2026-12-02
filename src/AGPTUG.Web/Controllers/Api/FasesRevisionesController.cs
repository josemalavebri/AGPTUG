namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class FaseRevisionesController : BaseApiController
{
    private readonly IFaseRevisionService _faseRevisionService;

    public FaseRevisionesController(
        IFaseRevisionService faseRevisionService)
    {
        _faseRevisionService = faseRevisionService;
    }

    [HttpGet("{revisionId:int}")]
    public async Task<IActionResult> GetByRevisionId(int revisionId)
    {
        var fases = await _faseRevisionService
            .GetByRevisionIdAsync(revisionId);

        return Success(fases);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        FaseRevisionCreateRequestDto request)
    {
        await _faseRevisionService.CreateAsync(request);

        return SuccessNoContent();
    }
}
